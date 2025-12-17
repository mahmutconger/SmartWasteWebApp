using Microsoft.AspNetCore.Mvc;
using SmartWasteManagement.Data;
using SmartWasteManagement.Models;
using Newtonsoft.Json;
using System.Net.Http;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;
using System.Diagnostics; // ✅ Python işlemi için eklendi
using System.IO;          // ✅ Dosya yolları için eklendi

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

        // ✅ EKLENDİ: Sayfayı açmak için Index metodu
        public IActionResult Index()
        {
            return View();
        }

        // 1. GERÇEK ÜRÜNLERİ ÇEK (Open Food Facts API)
        [HttpPost]
        public async Task<IActionResult> SeedFromApi()
        {
            try
            {
                // Kategorileri ekle (Yoksa)
                if (!_context.Categories.Any())
                {
                    _context.Categories.AddRange(
                        new Category { CategoryName = "Atıştırmalık", Description = "Bisküvi, çikolata vb." },
                        new Category { CategoryName = "İçecek", Description = "Su, meyve suyu vb." },
                        new Category { CategoryName = "Süt Ürünleri", Description = "Süt, yoğurt, peynir" },
                        new Category { CategoryName = "Temel Gıda", Description = "Bakliyat, un, yağ" }
                    );
                    await _context.SaveChangesAsync();
                }

                // API'den veri çek
                var client = _httpClientFactory.CreateClient();
                client.DefaultRequestHeaders.Add("User-Agent", "SmartWasteApp/1.0");
                string url = "https://tr.openfoodfacts.org/cgi/search.pl?search_terms=&search_simple=1&action=process&json=1&page_size=50&page=1";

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

                        if (!_context.Products.Any(p => p.ProductName == fullName))
                        {
                            _context.Products.Add(new Product
                            {
                                ProductName = fullName,
                                Price = rand.Next(15, 250),
                                StockQuantity = rand.Next(20, 500),
                                CriticalStockLevel = 10,
                                CategoryID = categories[rand.Next(categories.Count)].CategoryID,
                                ExpirationDate = DateTime.Now.AddDays(rand.Next(30, 365))
                            });
                            addedCount++;
                        }
                    }
                    await _context.SaveChangesAsync();
                }

                // Admin Kullanıcısı Ekle (Yoksa)
                if (!_context.Users.Any())
                {
                    _context.Users.Add(new User { FullName = "Admin", Email = "admin@smartwaste.com", PasswordHash = "123", Role = "Admin", CreatedAt = DateTime.Now });
                    await _context.SaveChangesAsync();
                }

                TempData["Success"] = $"✅ {addedCount} adet gerçek ürün API'den çekildi ve veritabanına eklendi.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "❌ Hata: " + ex.Message;
            }

            // ✅ DÜZELTİLDİ: Artık kendi sayfasına (Index) dönüyor
            return RedirectToAction("Index");
        }

        // 2. YAPAY ZEKA İÇİN AKILLI VERİ SİMÜLASYONU
        [HttpPost]
        public async Task<IActionResult> GenerateSmartHistory()
        {
            try
            {
                // Eski satışları temizle
                if (_context.Sales.Any())
                {
                    _context.Sales.RemoveRange(_context.Sales);
                    await _context.SaveChangesAsync();
                }

                var products = _context.Products.ToList();
                var user = _context.Users.FirstOrDefault();

                if (products.Count == 0 || user == null)
                {
                    TempData["Error"] = "❌ Önce ürünleri ve kullanıcıyı oluşturmalısınız (Yukarıdaki butonu kullanın).";
                    // ✅ DÜZELTİLDİ
                    return RedirectToAction("Index");
                }

                var sales = new List<Sale>();
                var rand = new Random();
                DateTime startDate = DateTime.Now.AddYears(-1);
                int totalDays = 365;

                foreach (var prod in products)
                {
                    // Ürün Analizi
                    string name = prod.ProductName.ToLower();
                    bool isDrink = name.Contains("su") || name.Contains("kola") || name.Contains("meyve") || name.Contains("gazoz");
                    bool isSnack = name.Contains("bisküvi") || name.Contains("çikolata") || name.Contains("cips") || name.Contains("gofret");

                    int baseVolume = rand.Next(1, 5);
                    if (rand.Next(100) < 20) baseVolume = rand.Next(8, 20); // %20 ihtimalle popüler ürün

                    for (int i = 0; i < totalDays; i++)
                    {
                        DateTime currentDate = startDate.AddDays(i);
                        int dailyQty = baseVolume;

                        // SENARYO 1: YAZ ETKİSİ (İçecekler Artar)
                        if (isDrink && (currentDate.Month >= 6 && currentDate.Month <= 8)) dailyQty *= 3;

                        // SENARYO 2: HAFTA SONU ETKİSİ (Abur Cubur Artar)
                        if (isSnack && (currentDate.DayOfWeek == DayOfWeek.Saturday || currentDate.DayOfWeek == DayOfWeek.Sunday)) dailyQty *= 2;

                        // SENARYO 3: RASTGELE GÜRÜLTÜ (+-%30)
                        int noise = rand.Next((int)(-dailyQty * 0.3), (int)(dailyQty * 0.3));
                        dailyQty += noise;

                        if (dailyQty > 0)
                        {
                            sales.Add(new Sale
                            {
                                ProductID = prod.ProductID,
                                UserID = user.UserID,
                                Quantity = dailyQty,
                                TotalAmount = prod.Price * dailyQty,
                                SaleDate = currentDate.AddHours(rand.Next(9, 21))
                            });
                        }
                    }
                }

                // Hepsini kaydet
                await _context.Sales.AddRangeAsync(sales);
                await _context.SaveChangesAsync();

                TempData["Success"] = $"🧠 Yapay Zeka Hazır! Toplam {sales.Count} adet akıllı satış verisi üretildi.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Hata: " + ex.Message;
            }

            // ✅ DÜZELTİLDİ
            return RedirectToAction("Index");
        }

        // 3. PYTHON YAPAY ZEKA MOTORUNU ÇALIŞTIR (FİNAL DÜZELTME)
        [HttpPost]
        public IActionResult RunPythonAI()
        {
            try
            {
                // 1. Python Script dosyanın TAM Yolu
                string scriptPath = Path.Combine(Directory.GetCurrentDirectory(), "AI_Engine", "forecast.py");

                // 2. Python Exe Yolu (Senin bilgisayarındaki yol)
                string pythonExePath = @"C:\Users\Abdullah\anaconda3\python.exe";

                if (!System.IO.File.Exists(pythonExePath))
                {
                    TempData["Error"] = $"Python bulunamadı: {pythonExePath}";
                    return RedirectToAction("Index");
                }

                ProcessStartInfo start = new ProcessStartInfo();
                start.FileName = pythonExePath;
                start.Arguments = $"\"{scriptPath}\"";
                start.WorkingDirectory = Path.GetDirectoryName(scriptPath);

                // --- KRİTİK AYARLAR BAŞLANGIÇ ---

                // A) C# Tarafı: Çıktıları UTF-8 olarak okuyalım (Emoji desteği için)
                start.StandardOutputEncoding = System.Text.Encoding.UTF8; // <--- BU EKSİKTİ
                start.StandardErrorEncoding = System.Text.Encoding.UTF8;

                // B) Python Tarafı: Python'u UTF-8 çıktı vermeye zorlayalım
                // Bu satır, Windows konsol dil ayarı ne olursa olsun Python'un UTF-8 basmasını sağlar.
                start.EnvironmentVariables["PYTHONIOENCODING"] = "utf-8";

                // --- KRİTİK AYARLAR BİTİŞ ---

                start.UseShellExecute = false;
                start.RedirectStandardOutput = true;
                start.RedirectStandardError = true;
                start.CreateNoWindow = true;

                using (Process process = Process.Start(start))
                {
                    string result = process.StandardOutput.ReadToEnd();
                    string stderr = process.StandardError.ReadToEnd();

                    process.WaitForExit();

                    if (!string.IsNullOrEmpty(stderr) && string.IsNullOrEmpty(result))
                    {
                        TempData["Error"] = "Python Hatası: " + stderr;
                    }
                    else
                    {
                        // Başarılı mesajını göster
                        TempData["Success"] = "🧠 " + result;
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Sistem Hatası: " + ex.Message;
            }

            return RedirectToAction("Index");
        }
    }

    public class OffResponse { public List<OffProduct> products { get; set; } }
    public class OffProduct { public string product_name { get; set; } public string brands { get; set; } }
}