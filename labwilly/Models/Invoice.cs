using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace labwilly.Models
{
    public class Invoice
    {
        [Key]
        public int idInvoices { get; set; }

        [Required]
        public DateTime Date { get; set; }

        [Required]
        public string InvoiceNumber { get; set; } = null!;

        [Required]
        public decimal Total { get; set; }

        // FK → Customer
        public int Customers_idCustomers { get; set; }
        public Customer Customer { get; set; } = null!;

        // 1 - N con Details
        public ICollection<Detail>? Details { get; set; } = new List<Detail>();
    }


}
