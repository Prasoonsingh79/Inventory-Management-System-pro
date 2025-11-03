using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;

namespace InventoryManagementWeb.Models.ViewModels
{
    public class SalesReportViewModel
    {
        public DateTime TargetDate { get; set; }
        public DailySalesViewModel? TodaysSales { get; set; }
        public List<DailySalesViewModel> SalesByDate { get; set; } = new();
        public List<SelectListItem> AvailableDates { get; set; } = new();
    }
}
