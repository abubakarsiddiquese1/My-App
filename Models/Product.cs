using System.ComponentModel.DataAnnotations;

namespace My_App.Models
{
    public class Product
    {
        [Key]
        public int ProductId { get; set; }

        [Required(ErrorMessage = "Product name is required")]
        [StringLength(150)]
        public string ProductName { get; set; } = null!;

        [StringLength(1000)]
        public string? Description { get; set; }

        // Ek product ki kai variations ho sakti hain
        public List<ProductVariation> Variations { get; set; } = new();
    }
}