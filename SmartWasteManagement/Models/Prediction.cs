using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartWasteManagement.Models
{
    public class Prediction
    {
        [Key]
        public int PredictionID { get; set; }

        public int ProductID { get; set; }
        public virtual Product? Product { get; set; }

        public int PredictedDemand { get; set; } // Gelecek ay tahmini satış

        [Column(TypeName = "decimal(5,2)")]
        public decimal RiskScore { get; set; } // Atık riski (0-100 arası)

        public DateTime PredictionDate { get; set; } = DateTime.Now;
    }
}