using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartWasteManagement.Data;
using SmartWasteManagement.Models;

namespace SmartWasteManagement.Controllers
{
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // 1. View'lerden Raporları Çek
            var criticalStocks = await _context.CriticalStocks.ToListAsync();
            var salesSummary = await _context.SalesSummaries.ToListAsync();
            var wasteAnalysis = await _context.WasteAnalyses.ToListAsync();

            // 2. YENİ: Yapay Zeka Tahminlerini Çek (Risk sırasına göre)
            // Include(p => p.Product) diyerek ürün isimlerini de alıyoruz.
            var predictions = await _context.Predictions
                                            .Include(p => p.Product)
                                            .OrderByDescending(p => p.RiskScore) // En riskli ürünler üstte
                                            .ToListAsync();
            int totalProducts = await _context.Products.CountAsync();

            // 3. Paketi Hazırla
            var model = new DashboardContainer
            {
                CriticalStocks = criticalStocks,
                SalesSummaries = salesSummary,
                WasteAnalyses = wasteAnalysis,
                Predictions = predictions, // Kutuya koyduk
                TotalProductCount = totalProducts
            };

            return View(model);
        }
    }
}