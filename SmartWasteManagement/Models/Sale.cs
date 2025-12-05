using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartWasteManagement.Models
{
    public class Sale
    {
        [Key]
        public int SaleID { get; set; }

        // İlişkiler
        public int UserID { get; set; }
        public virtual User? User { get; set; }

        public int ProductID { get; set; }
        public virtual Product? Product { get; set; }

        public int Quantity { get; set; }

        public DateTime SaleDate { get; set; } = DateTime.Now;

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }
    }
}