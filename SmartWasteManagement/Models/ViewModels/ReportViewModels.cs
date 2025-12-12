using System;
using System.Collections.Generic;

namespace SmartWasteManagement.Models.ViewModels
{
    public class SalesReportViewModel
    {
        public decimal TotalRevenue { get; set; }
        public int TotalSalesCount { get; set; }
        public List<SaleItemViewModel> Sales { get; set; } = new List<SaleItemViewModel>();
    }

    public class SaleItemViewModel
    {
        public string ProductName { get; set; }
        public string CategoryName { get; set; }
        public int Quantity { get; set; }
        public decimal TotalPrice { get; set; }
        public DateTime Date { get; set; }
    }

    public class StockReportViewModel
    {
        public string ProductName { get; set; }
        public string CategoryName { get; set; }
        public int StockQuantity { get; set; }
        public int CriticalLevel { get; set; }
        public string Status { get; set; }
    }
}