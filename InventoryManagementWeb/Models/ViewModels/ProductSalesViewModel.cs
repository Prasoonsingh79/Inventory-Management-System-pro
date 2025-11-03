namespace InventoryManagementWeb.Models.ViewModels
{
    public class ProductSalesViewModel
    {
        public string ProductName { get; set; } = string.Empty;
        public int TotalQuantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalAmount { get; set; }
    }
}
