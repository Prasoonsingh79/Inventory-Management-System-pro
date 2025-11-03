using System.Collections.Generic;

namespace InventoryManagementWeb.Models.ViewModels
{
    public class DailySalesViewModel
    {
        public DateTime Date { get; set; }
        public int InvoiceCount { get; set; }
        public decimal TotalSales { get; set; }
        public List<ProductSalesViewModel> Products { get; set; } = new();
    }
}
