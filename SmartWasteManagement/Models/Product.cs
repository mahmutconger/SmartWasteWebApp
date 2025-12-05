using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartWasteManagement.Models
{
    public class Product
    {
        [Key]
        public int ProductID { get; set; }

        [Required]
        [StringLength(100)]
        public string ProductName { get; set; }

        // Fiyat alanı (SQL'de decimal olarak tutulur)
        [Column(TypeName = "decimal(18,2)")]
        [Range(0, double.MaxValue, ErrorMessage = "Fiyat 0'dan küçük olamaz.")]
        public decimal Price { get; set; }

        // Stok takibi
        [Range(0, int.MaxValue)]
        public int StockQuantity { get; set; }

        // Atık yönetimi için kritik: Son kullanma tarihi
        public DateTime ExpirationDate { get; set; }

        // Kritik stok seviyesi (Otomatik uyarı için)
        public int CriticalStockLevel { get; set; } = 10;

        // İlişki: Hangi kategoriye ait?
        public int CategoryID { get; set; }
        public virtual Category? Category { get; set; }

        public virtual ICollection<WasteLog>? WasteLogs { get; set; }
    }
}