using System;

namespace InventoryManagementWeb.ViewModels
{
    public class DailySalesViewModel
    {
        public DateTime Date { get; set; }
        public decimal TotalSales { get; set; }
        public int InvoiceCount { get; set; }
    }
}
