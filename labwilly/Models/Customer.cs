using System.ComponentModel.DataAnnotations;

namespace labwilly.Models
{
    public class Customer
    {
        [Key]
        public int idCustomers { get; set; }

        [Required]
        public string FirstName { get; set; } = null!;

        [Required]
        public string LastName { get; set; } = null!;

        [Required]
        public string DocumentNumber { get; set; } = null!;

        public bool IsDeleted { get; set; } = false;

        // 1 - N con Invoices
        public ICollection<Invoice>? Invoices { get; set; } = new List<Invoice>();
    }
}
