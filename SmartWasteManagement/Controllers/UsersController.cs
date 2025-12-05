using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SmartWasteManagement.Data;
using SmartWasteManagement.Models;

namespace SmartWasteManagement.Controllers
{
    public class UsersController : Controller
    {
        private readonly ApplicationDbContext _context;

        public UsersController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Users
        public async Task<IActionResult> Index()
        {
            return View(await _context.Users.ToListAsync());
        }

        // GET: Users/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _context.Users
                .FirstOrDefaultAsync(m => m.UserID == id);
            if (user == null)
            {
                return NotFound();
            }

            return View(user);
        }

        // GET: Users/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Users/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("UserID,FullName,Email,PasswordHash,Role,CreatedAt")] User user)
        {
            if (ModelState.IsValid)
            {
                _context.Add(user);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(user);
        }

        // GET: Users/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound();
            }
            return View(user);
        }

        // POST: Users/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("UserID,FullName,Email,PasswordHash,Role,CreatedAt")] User user)
        {
            if (id != user.UserID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(user);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!UserExists(user.UserID))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(user);
        }

        // GET: Users/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _context.Users
                .FirstOrDefaultAsync(m => m.UserID == id);
            if (user == null)
            {
                return NotFound();
            }

            return View(user);
        }

        // POST: Users/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user != null)
            {
                _context.Users.Remove(user);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool UserExists(int id)
        {
            return _context.Users.Any(e => e.UserID == id);
        }
        // GET: Users/Profile
        public async Task<IActionResult> Profile()
        {
            // Normalde burada giriş yapmış kullanıcının ID'sini alırız.
            // Şimdilik test amaçlı veritabanındaki ilk kullanıcıyı (Admin) çekiyoruz.
            var user = await _context.Users.FirstOrDefaultAsync();

            if (user == null)
            {
                return NotFound("Kullanıcı bulunamadı.");
            }

            return View(user);
        }

        // GET: Users/Logout
        public IActionResult Logout()
        {
            // Çıkış yapınca Giriş (Login) sayfasına gönder
            return RedirectToAction("Login", "Users");
        }
        // GET: Users/Login
        public IActionResult Login()
        {
            return View();
        }

        // GET: Users/Register
        public IActionResult Register()
        {
            return View();
        }
        // POST: Users/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register([Bind("FullName,Email,PasswordHash")] User user)
        {
            // Eksik alanları kodla tamamlıyoruz
            user.Role = "Musteri";
            user.CreatedAt = DateTime.Now;

            // --- KRİTİK DÜZELTME BURASI ---
            // Formdan Role gelmediği için sistem hata veriyor. 
            // "Role alanındaki hatayı görmezden gel" diyoruz.
            ModelState.Remove("Role");
            // -----------------------------

            if (ModelState.IsValid)
            {
                // 1. Bu e-posta daha önce alınmış mı?
                var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == user.Email);
                if (existingUser != null)
                {
                    ModelState.AddModelError("Email", "Bu e-posta adresi zaten kayıtlı.");
                    return View(user);
                }

                _context.Add(user);
                await _context.SaveChangesAsync();

                // Kayıt başarılıysa Login'e yönlendir
                return RedirectToAction(nameof(Login));
            }

            // Eğer buraya düşerse kayıt başarısız demektir.
            return View(user);
        }
        // POST: Users/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string Email, string Password)
        {
            if (string.IsNullOrEmpty(Email) || string.IsNullOrEmpty(Password))
            {
                ViewBag.Error = "Lütfen e-posta ve şifre giriniz.";
                return View();
            }

            // Veritabanında bu kullanıcı var mı?
            // NOT: Gerçek projelerde şifreler Hash'lenmiş olmalı (MD5/SHA256). 
            // Şimdilik veritabanındaki düz metin şifre ile karşılaştırıyoruz.
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == Email && u.PasswordHash == Password);

            if (user != null)
            {
                // --- GİRİŞ BAŞARILI ---

                // Burada normalde Session veya Cookie (Çerez) oluşturulur.
                // Şimdilik basitçe Dashboard'a yönlendiriyoruz.
                return RedirectToAction("Index", "Dashboard");
            }
            else
            {
                // --- GİRİŞ BAŞARISIZ ---
                ViewBag.Error = "E-posta veya şifre hatalı!";
                return View();
            }
        }
    }
}
