namespace InventoryManagementWeb.Models
{
    public class Customer
    {
        public int CustomerId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string? Address { get; set; }
        
        // Navigation property
        public List<Invoice> Invoices { get; set; } = new List<Invoice>();
    }
}
