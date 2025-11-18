using System.ComponentModel.DataAnnotations;

namespace labwilly.Models
{
    public class Product
    {
        [Key]
        public int idProducts { get; set; }

        [Required]
        public string Name { get; set; } = null!;

        [Required]
        public decimal Price { get; set; }

        public bool IsDeleted { get; set; } = false;

        // 1 - N con Details
        public ICollection<Detail>? Details { get; set; } = new List<Detail>();
    }

}