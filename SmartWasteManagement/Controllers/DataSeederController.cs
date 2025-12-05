using Microsoft.AspNetCore.Mvc;
using SmartWasteManagement.Data;
using SmartWasteManagement.Models;
using Newtonsoft.Json; // Yeni yüklediğimiz paket
using System.Net.Http;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;

namespace SmartWasteManagement.Controllers
{
    public class DataSeederController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IHttpClientFactory _httpClientFactory;

        public DataSeederController(ApplicationDbContext context, IHttpClientFactory httpClientFactory)
        {
            _context = context;
            _httpClientFactory = httpClientFactory;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SeedFromApi()
        {
            // 1. Kategorileri Oluştur (Eğer boşsa)
            if (!_context.Categories.Any())
            {
                var cats = new[]
                {
                    new Category { CategoryName = "Atıştırmalık", Description = "Bisküvi, çikolata vb." },
                    new Category { CategoryName = "İçecek", Description = "Su, meyve suyu vb." },
                    new Category { CategoryName = "Süt Ürünleri", Description = "Süt, yoğurt, peynir" },
                    new Category { CategoryName = "Temel Gıda", Description = "Bakliyat, un, yağ" }
                };
                _context.Categories.AddRange(cats);
                await _context.SaveChangesAsync();
            }

            // 2. Open Food Facts API'den Gerçek Veri Çek
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/91.0.4472.124 Safari/537.36");

            // Türkiye'deki ürünleri arayan URL
            string url = "https://tr.openfoodfacts.org/cgi/search.pl?search_terms=&search_simple=1&action=process&json=1&page_size=20&page=1";
            try
            {
                var response = await client.GetStringAsync(url);
                var data = JsonConvert.DeserializeObject<OffResponse>(response);

                var categories = _context.Categories.ToList();
                var rand = new Random();
                int addedCount = 0;

                if (data?.products != null)
                {
                    foreach (var item in data.products)
                    {
                        if (string.IsNullOrEmpty(item.product_name)) continue;

                        string fullName = string.IsNullOrEmpty(item.brands) ? item.product_name : $"{item.brands} - {item.product_name}";

                        // Ürün daha önce eklenmemişse ekle
                        if (!_context.Products.Any(p => p.ProductName == fullName))
                        {
                            var prod = new Product
                            {
                                ProductName = fullName,
                                Price = rand.Next(15, 250), // Fiyatı simüle ediyoruz
                                StockQuantity = rand.Next(20, 500),
                                CriticalStockLevel = 10,
                                CategoryID = categories[rand.Next(categories.Count)].CategoryID,
                                ExpirationDate = DateTime.Now.AddDays(rand.Next(30, 365))
                            };
                            _context.Products.Add(prod);
                            addedCount++;
                        }
                    }
                    await _context.SaveChangesAsync();
                }

                // 3. Kullanıcı Oluştur (Eğer boşsa)
                if (!_context.Users.Any())
                {
                    _context.Users.Add(new User { FullName = "Admin", Email = "admin@smartwaste.com", PasswordHash = "123", Role = "Admin", CreatedAt = DateTime.Now });
                    await _context.SaveChangesAsync();
                }

                // 4. Geçmiş Satış Verisi Üret (Machine Learning için 1000 kayıt)
                if (_context.Sales.Count() < 100)
                {
                    var allProducts = _context.Products.ToList();
                    var user = _context.Users.First();
                    var sales = new List<Sale>();

                    for (int i = 0; i < 1000; i++)
                    {
                        var randomProduct = allProducts[rand.Next(allProducts.Count)];
                        int qty = rand.Next(1, 8);

                        sales.Add(new Sale
                        {
                            ProductID = randomProduct.ProductID,
                            UserID = user.UserID,
                            Quantity = qty,
                            TotalAmount = randomProduct.Price * qty,
                            SaleDate = DateTime.Now.AddDays(-rand.Next(1, 365)) // Son 1 yıl içine dağıt
                        });
                    }
                    _context.Sales.AddRange(sales);
                    await _context.SaveChangesAsync();
                }

                ViewBag.Message = $"✅ Başarılı! {addedCount} gerçek ürün çekildi ve satış verileri oluşturuldu.";
            }
            catch (Exception ex)
            {
                ViewBag.Message = "❌ Hata: " + ex.Message;
            }

            return View("Index");
        }
        // ... (SeedFromApi metodu yukarıda kalsın, bunu altına ekle) ...

        [HttpPost]
        public async Task<IActionResult> GenerateSmartHistory()
        {
            // 1. Önce eski, sıkıcı satış verilerini temizleyelim (Ürünler kalsın)
            if (_context.Sales.Any())
            {
                _context.Sales.RemoveRange(_context.Sales);
                await _context.SaveChangesAsync();
            }

            var products = _context.Products.ToList();
            var user = _context.Users.FirstOrDefault(); // İlk kullanıcıyı al
            var sales = new List<Sale>();
            var rand = new Random();

            // Tarih aralığı: Son 1 yıl
            DateTime startDate = DateTime.Now.AddYears(-1);
            int totalDays = 365;

            foreach (var prod in products)
            {
                // Ürüne "Karakter" Analizi Yapalım
                bool isDrink = prod.ProductName.ToLower().Contains("su") || prod.ProductName.ToLower().Contains("kola") || prod.ProductName.ToLower().Contains("ayran") || prod.ProductName.ToLower().Contains("meyve");
                bool isSnack = prod.ProductName.ToLower().Contains("bisküvi") || prod.ProductName.ToLower().Contains("çikolata") || prod.ProductName.ToLower().Contains("cips") || prod.ProductName.ToLower().Contains("kraker");
                bool isBasic = !isDrink && !isSnack; // Diğerleri temel gıda olsun

                // Ürünün "Popülerlik" seviyesi (Bazı ürünler az, bazıları çok satar)
                int baseVolume = rand.Next(1, 5); // Standart ürün günde 1-5 satar
                if (rand.Next(100) < 20) baseVolume = rand.Next(10, 30); // %20 ihtimalle "Çok Satan" ürün olsun (Günde 10-30)

                for (int i = 0; i < totalDays; i++)
                {
                    DateTime currentDate = startDate.AddDays(i);
                    int dailyQty = baseVolume;

                    // --- SENARYO 1: YAZ ETKİSİ (İçecekler Yazın 3 Kat Artar) ---
                    if (isDrink && (currentDate.Month >= 6 && currentDate.Month <= 8))
                    {
                        dailyQty *= 3;
                    }

                    // --- SENARYO 2: HAFTA SONU ETKİSİ (Abur Cubur Hafta Sonu 2 Kat Artar) ---
                    if (isSnack && (currentDate.DayOfWeek == DayOfWeek.Friday || currentDate.DayOfWeek == DayOfWeek.Saturday || currentDate.DayOfWeek == DayOfWeek.Sunday))
                    {
                        dailyQty *= 2;
                    }

                    // --- SENARYO 3: RASTGELE DALGALANMA (Her gün aynısı olmaz) ---
                    // Satış adedine %30 eksi/artı oynama payı verelim
                    int noise = rand.Next((int)(-dailyQty * 0.3), (int)(dailyQty * 0.3));
                    dailyQty += noise;

                    // Satış varsa kaydet (0 veya eksi olmasın)
                    if (dailyQty > 0)
                    {
                        sales.Add(new Sale
                        {
                            ProductID = prod.ProductID,
                            UserID = user.UserID,
                            Quantity = dailyQty,
                            TotalAmount = prod.Price * dailyQty,
                            SaleDate = currentDate.AddHours(rand.Next(8, 22)) // Mesai saatleri
                        });
                    }
                }
            }

            // Veritabanına Toplu Ekleme (Bulk Insert)
            // Performans için 1000'er 1000'er ekleyebiliriz ama şimdilik direkt ekleyelim
            await _context.Sales.AddRangeAsync(sales);
            await _context.SaveChangesAsync();

            ViewBag.Message = $"✅ AKILLI VERİ SİMÜLASYONU TAMAMLANDI! {sales.Count} adet 'desenli' satış verisi oluşturuldu. Şimdi Python kodunu tekrar çalıştır.";
            return View("Index");
        }
    }

    // API Cevabı İçin Yardımcı Sınıflar
    public class OffResponse { public List<OffProduct> products { get; set; } }
    public class OffProduct { public string product_name { get; set; } public string brands { get; set; } }
}