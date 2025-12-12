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
    public class SalesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SalesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Sales
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Sales.Include(s => s.Product).Include(s => s.User);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Sales/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sale = await _context.Sales
                .Include(s => s.Product)
                .Include(s => s.User)
                .FirstOrDefaultAsync(m => m.SaleID == id);
            if (sale == null)
            {
                return NotFound();
            }

            return View(sale);
        }

        // GET: Sales/Create
        // GET: Sales/Create (Sayfayı ilk açan metod - EKSİK OLAN BU)
        public IActionResult Create()
        {
            ViewData["ProductID"] = new SelectList(_context.Products, "ProductID", "ProductName");
            ViewData["UserID"] = new SelectList(_context.Users, "UserID", "FullName");
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int UserID, int ProductID, int Quantity)
        {
            // Formdan gelen verilerle Stored Procedure'ü çağırıyoruz
            // Bu işlem: 
            // 1. Satışı kaydeder.
            // 2. Fiyatı otomatik bulur.
            // 3. Stoktan adedi düşer.
    
            // NOT: Veritabanında sp_MakeSale prosedürünün olduğundan emin olmalıyız.
            // Migration ile zaten eklemiştik.

            try
            {
                // SQL Komutu: EXEC sp_MakeSale @UserID, @ProductID, @Quantity
                await _context.Database.ExecuteSqlRawAsync(
                    "CALL sp_MakeSale({0}, {1}, {2})",
                    UserID, ProductID, Quantity
                );

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                // Hata olursa (örn: Stok yetersizse) hata mesajı gösterelim
                ModelState.AddModelError("", "Satış yapılırken hata oluştu: " + ex.Message);
            }

            // Hata olursa formu tekrar doldurmak için listeleri yeniden gönder
            ViewData["ProductID"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Products, "ProductID", "ProductName", ProductID);
            ViewData["UserID"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Users, "UserID", "FullName", UserID);
            return View();
        }

        // GET: Sales/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sale = await _context.Sales.FindAsync(id);
            if (sale == null)
            {
                return NotFound();
            }
            ViewData["ProductID"] = new SelectList(_context.Products, "ProductID", "ProductName", sale.ProductID);
            ViewData["UserID"] = new SelectList(_context.Users, "UserID", "Email", sale.UserID);
            return View(sale);
        }

        // POST: Sales/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("SaleID,UserID,ProductID,Quantity,SaleDate,TotalAmount")] Sale sale)
        {
            if (id != sale.SaleID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(sale);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SaleExists(sale.SaleID))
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
            ViewData["ProductID"] = new SelectList(_context.Products, "ProductID", "ProductName", sale.ProductID);
            ViewData["UserID"] = new SelectList(_context.Users, "UserID", "Email", sale.UserID);
            return View(sale);
        }

        // GET: Sales/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sale = await _context.Sales
                .Include(s => s.Product)
                .Include(s => s.User)
                .FirstOrDefaultAsync(m => m.SaleID == id);
            if (sale == null)
            {
                return NotFound();
            }

            return View(sale);
        }

        // POST: Sales/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var sale = await _context.Sales.FindAsync(id);
            if (sale != null)
            {
                _context.Sales.Remove(sale);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool SaleExists(int id)
        {
            return _context.Sales.Any(e => e.SaleID == id);
        }
    }
}
