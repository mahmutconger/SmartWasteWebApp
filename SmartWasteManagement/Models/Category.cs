using System.ComponentModel.DataAnnotations;

namespace SmartWasteManagement.Models
{
    public class Category
    {
        [Key]
        public int CategoryID { get; set; }

        [Required(ErrorMessage = "Kategori adı zorunludur.")]
        [StringLength(50)]
        public string CategoryName { get; set; }

        public string? Description { get; set; }

        // İlişki: Bir kategoride birden fazla ürün olabilir
        public virtual ICollection<Product>? Products { get; set; }
    }
}