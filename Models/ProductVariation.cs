using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace My_App.Models
{
    public class ProductVariation
    {
        [Key]
        public int VariationId { get; set; }

        // Kis product ki variation hai
        public int ProductId { get; set; }
        public Product? Product { get; set; }

        [Required, StringLength(50)]
        public string VariationName { get; set; } = null!;   // maslan Size, Color

        [Required, StringLength(50)]
        public string VariationValue { get; set; } = null!;  // maslan Large, Red

        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        public int Stock { get; set; }
    }
}