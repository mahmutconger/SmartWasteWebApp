using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartWasteManagement.Data;
using SmartWasteManagement.Models.ViewModels;
using System.Linq;
using System.Threading.Tasks;

namespace SmartWasteManagement.Controllers
{
    public class ReportsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReportsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Sales()
        {
            var salesData = await _context.Sales
                .Include(s => s.Product).ThenInclude(p => p.Category)
                .OrderByDescending(s => s.SaleDate)
                .Select(s => new SaleItemViewModel
                {
                    ProductName = s.Product.ProductName,
                    CategoryName = s.Product.Category.CategoryName,
                    Quantity = s.Quantity,
                    TotalPrice = s.TotalAmount,
                    Date = s.SaleDate
                }).ToListAsync();

            var model = new SalesReportViewModel
            {
                TotalRevenue = salesData.Sum(x => x.TotalPrice),
                TotalSalesCount = salesData.Sum(x => x.Quantity),
                Sales = salesData
            };
            return View(model);
        }

        public async Task<IActionResult> Stock()
        {
            var stocks = await _context.Products
                .Include(p => p.Category)
                .Select(p => new StockReportViewModel
                {
                    ProductName = p.ProductName,
                    CategoryName = p.Category.CategoryName,
                    StockQuantity = p.StockQuantity,
                    CriticalLevel = p.CriticalStockLevel,
                    Status = p.StockQuantity <= p.CriticalStockLevel ? "Kritik" : "Normal"
                }).OrderBy(x => x.StockQuantity).ToListAsync();
            return View(stocks);
        }

        public async Task<IActionResult> Financial()
        {
            var totalSales = await _context.Sales.SumAsync(s => s.TotalAmount);
            var stockValue = await _context.Products.SumAsync(p => p.StockQuantity * p.Price);
            var wasteCost = await _context.WasteLogs.Include(w => w.Product).SumAsync(w => w.Quantity * w.Product.Price);

            ViewBag.TotalSales = totalSales;
            ViewBag.StockValue = stockValue;
            ViewBag.WasteCost = wasteCost;
            ViewBag.NetProfit = totalSales - wasteCost;
            return View();
        }
    }
}