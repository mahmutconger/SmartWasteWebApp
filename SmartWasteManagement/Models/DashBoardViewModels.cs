using System.ComponentModel.DataAnnotations.Schema;

namespace SmartWasteManagement.Models
{
    // 1. Kritik Stok Raporu Modeli
    public class CriticalStockViewModel
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public int StockQuantity { get; set; }
        public int CriticalStockLevel { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }
    }

    // 2. Satış Özeti Modeli
    public class SalesSummaryViewModel
    {
        public string ProductName { get; set; }
        public int TotalSold { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalRevenue { get; set; }
    }

    // 3. Atık Analizi Modeli
    public class WasteAnalysisViewModel
    {
        public string WasteReason { get; set; }
        public int IncidentCount { get; set; }
        public int TotalItemsLost { get; set; }
    }
    // Tüm Dashboard verilerini tek pakette View'a taşımak için ana kapsayıcı sınıf
    public class DashboardContainer
    {
        public List<CriticalStockViewModel> CriticalStocks { get; set; }
        public List<SalesSummaryViewModel> SalesSummaries { get; set; }
        public List<WasteAnalysisViewModel> WasteAnalyses { get; set; }

        // YENİ EKLENEN KISIM: Yapay Zeka Tahminleri
        public List<Prediction> Predictions { get; set; }
        public int TotalProductCount { get; set; }
    }

}