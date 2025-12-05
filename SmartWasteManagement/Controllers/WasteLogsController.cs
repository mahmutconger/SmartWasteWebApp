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
    public class WasteLogsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public WasteLogsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: WasteLogs
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.WasteLogs.Include(w => w.Product);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: WasteLogs/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var wasteLog = await _context.WasteLogs
                .Include(w => w.Product)
                .FirstOrDefaultAsync(m => m.LogID == id);
            if (wasteLog == null)
            {
                return NotFound();
            }

            return View(wasteLog);
        }

        // GET: WasteLogs/Create
        public IActionResult Create()
        {
            ViewData["ProductID"] = new SelectList(_context.Products, "ProductID", "ProductName");
            return View();
        }

        // POST: WasteLogs/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int ProductID, string WasteReason, int Quantity)
        {
            try
            {
                // Stored Procedure çağırıyoruz: Hem atığı kaydeder hem stoğu düşer.
                await _context.Database.ExecuteSqlRawAsync(
                    "CALL sp_LogWaste({0}, {1}, {2})",
                    ProductID, Quantity, WasteReason
                );
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Hata oluştu: " + ex.Message);
            }

            // Hata olursa sayfayı tekrar yükle
            ViewData["ProductID"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Products, "ProductID", "ProductName", ProductID);
            return View();
        }

        // GET: WasteLogs/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var wasteLog = await _context.WasteLogs.FindAsync(id);
            if (wasteLog == null)
            {
                return NotFound();
            }
            ViewData["ProductID"] = new SelectList(_context.Products, "ProductID", "ProductName", wasteLog.ProductID);
            return View(wasteLog);
        }

        // POST: WasteLogs/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("LogID,ProductID,WasteReason,Quantity,LogDate")] WasteLog wasteLog)
        {
            if (id != wasteLog.LogID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(wasteLog);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!WasteLogExists(wasteLog.LogID))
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
            ViewData["ProductID"] = new SelectList(_context.Products, "ProductID", "ProductName", wasteLog.ProductID);
            return View(wasteLog);
        }

        // GET: WasteLogs/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var wasteLog = await _context.WasteLogs
                .Include(w => w.Product)
                .FirstOrDefaultAsync(m => m.LogID == id);
            if (wasteLog == null)
            {
                return NotFound();
            }

            return View(wasteLog);
        }

        // POST: WasteLogs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var wasteLog = await _context.WasteLogs.FindAsync(id);
            if (wasteLog != null)
            {
                _context.WasteLogs.Remove(wasteLog);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool WasteLogExists(int id)
        {
            return _context.WasteLogs.Any(e => e.LogID == id);
        }
    }
}
