using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

namespace InventoryManagementWeb.Models
{
    public class Invoice
    {
        public int InvoiceId { get; set; }
        public int CustomerId { get; set; }
        public Customer Customer { get; set; } = null!;
        public DateTime Date { get; set; } = DateTime.Now;
        
        [NotMapped]
        public DateTime InvoiceDate { get => Date; set => Date = value; }

        // Navigation property
        public List<InvoiceItem> InvoiceItems { get; set; } = new List<InvoiceItem>();

        public decimal TotalPrice => InvoiceItems?.Sum(i => i.TotalPrice) ?? 0;

    }
}
