using System.ComponentModel.DataAnnotations;

namespace SmartWasteManagement.Models
{
    public class WasteLog
    {
        [Key]
        public int LogID { get; set; }

        public int ProductID { get; set; }
        public virtual Product? Product { get; set; }

        // Neden atıldı? (Bozuk, Tarihi Geçmiş, Hasarlı)
        [StringLength(50)]
        public string WasteReason { get; set; }

        public int Quantity { get; set; }

        public DateTime LogDate { get; set; } = DateTime.Now;
    }
}