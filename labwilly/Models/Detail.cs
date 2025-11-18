using System.ComponentModel.DataAnnotations;

namespace labwilly.Models
{
    public class Detail
    {
        [Key]
        public int idDetails { get; set; }

        public int Products_idProducts { get; set; }
        public Product Product { get; set; } = null!;

        public int Invoices_idInvoices { get; set; }
        public Invoice Invoice { get; set; } = null!;

        [Required]
        public int Amount { get; set; }

        [Required]
        public decimal Price { get; set; }

        [Required]
        public decimal SubTotal { get; set; }
    }
}