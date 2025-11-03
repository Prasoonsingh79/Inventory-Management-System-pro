using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using InventoryManagementWeb.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using InventoryManagementWeb.Data;
using System.Linq;
using System.Threading.Tasks;
using InventoryManagementWeb.ViewModels;
using InventoryManagementWeb.Services;

namespace InventoryManagementWeb.Controllers;
[Authorize]
public class HomeController : Controller
{
    
    private readonly ILogger<HomeController> _logger;
    private readonly ApplicationDbContext _context;
    private readonly SalesService _salesService;

    public HomeController(ILogger<HomeController> logger, ApplicationDbContext context, SalesService salesService)
    {
        _logger = logger;
        _context = context;
        _salesService = salesService;
    }

    public async Task<IActionResult> Index()
    {
        var dashboardData = new DashboardViewModel
        {
            TotalCustomers = await _context.Customers.CountAsync(),
            TotalProducts = await _context.Products.CountAsync(),
            TotalInvoices = await _context.Invoices.CountAsync(),
            TotalSales = await _salesService.GetTotalSalesAsync()
        };

        return View(dashboardData);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    public async Task<IActionResult> DailySales()
    {
        var dailySales = await _salesService.GetDailySalesAsync();
        return View(dailySales);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
