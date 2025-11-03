using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Globalization;
using InventoryManagementWeb.Data;
using InventoryManagementWeb.Models;
using InventoryManagementWeb.Models.ViewModels;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace InventoryManagementWeb.Controllers
{
    [Authorize]
    [Route("Reports")]
    public class ReportsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ReportsController> _logger;

        private const int DefaultDaysToShow = 7;
        private const string DateFormat = "yyyy-MM-dd";

        public ReportsController(ApplicationDbContext context, ILogger<ReportsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // ✅ Daily Sales View
        [HttpGet("DailySales")]
        public async Task<IActionResult> DailySales(string? date = null)
        {
            try
            {
                // Parse or use today's date
                DateTime targetDate;
                if (string.IsNullOrEmpty(date) ||
                    !DateTime.TryParseExact(date, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out targetDate))
                {
                    targetDate = DateTime.Today;
                    date = targetDate.ToString(DateFormat);
                }

                var startDate = targetDate.AddDays(-DefaultDaysToShow + 1);
                var endDate = targetDate;

                // Load invoices & related items
                var sales = await _context.InvoiceItems
                    .Include(ii => ii.Invoice).ThenInclude(i => i.Customer)
                    .Include(ii => ii.Product)
                    .Where(ii => ii.Invoice.Date.Date >= startDate && ii.Invoice.Date.Date <= endDate)
                    .OrderByDescending(ii => ii.Invoice.Date)
                    .ToListAsync();

                // Available dates for dropdown (last 30)
                var availableDates = await _context.Invoices
                    .Where(i => i.Date.Date <= DateTime.Today)
                    .OrderByDescending(i => i.Date)
                    .Select(i => i.Date.Date)
                    .Distinct()
                    .Take(30)
                    .ToListAsync();

                // Group by date
                var salesByDate = sales
                    .GroupBy(s => s.Invoice.Date.Date)
                    .OrderByDescending(g => g.Key)
                    .Select(g =>
                    {
                        var products = g.GroupBy(x => new { x.ProductId, x.Product!.Name })
                            .Select(pg => new ProductSalesViewModel
                            {
                                ProductName = pg.Key.Name,
                                TotalQuantity = pg.Sum(x => x.Quantity),
                                UnitPrice = pg.First().Product!.Price,
                                TotalAmount = pg.Sum(x => x.Quantity * x.Product!.Price)
                            }).OrderBy(p => p.ProductName).ToList();

                        return new DailySalesViewModel
                        {
                            Date = g.Key,
                            InvoiceCount = g.Select(x => x.InvoiceId).Distinct().Count(),
                            TotalSales = products.Sum(p => p.TotalAmount),
                            Products = products
                        };
                    })
                    .ToList();

                // Today summary
                var todaySales = salesByDate.FirstOrDefault(s => s.Date == targetDate);

                var vm = new SalesReportViewModel
                {
                    TargetDate = targetDate,
                    TodaysSales = todaySales,
                    SalesByDate = salesByDate,
                    AvailableDates = availableDates.Select(d => new SelectListItem
                    {
                        Text = d.ToString("dd MMM yyyy"),
                        Value = d.ToString(DateFormat),
                        Selected = d.Date == targetDate.Date
                    }).ToList()
                };

                return View(vm);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating DailySales report");
                TempData["ErrorMessage"] = "⚠️ Unable to load report. Please try again.";
                return RedirectToAction("Index", "Home");
            }
        }

        // ✅ Export Daily Sales to PDF
        [HttpGet("ExportDailySalesPdf")]
        public async Task<IActionResult> ExportDailySalesPdf(DateTime? date)
        {
            try
            {
                var targetDate = date ?? DateTime.Today;

                var sales = await _context.InvoiceItems
                    .Include(ii => ii.Invoice)
                    .Include(ii => ii.Product)
                    .Where(ii => ii.Invoice.Date.Date == targetDate.Date)
                    .ToListAsync();

                var totalSales = sales.Sum(s => s.Quantity * (s.Product?.Price ?? 0));

                var document = Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        page.Size(PageSizes.A4);
                        page.Margin(30);
                        page.PageColor(Colors.White);
                        page.DefaultTextStyle(x => x.FontSize(10));

                        // Header
                        page.Header().Row(row =>
                        {
                            row.RelativeColumn().Text("🧾 Daily Sales Report").Bold().FontSize(18).FontColor(Colors.Blue.Medium);
                            row.ConstantColumn(100).AlignRight().Text(DateTime.Now.ToString("dd MMM yyyy"));
                        });

                        // Body
                        page.Content().PaddingVertical(10).Column(col =>
                        {
                            col.Spacing(10);

                            col.Item().Text($"Report Date: {targetDate:dd MMM yyyy}").FontSize(12);

                            if (sales.Any())
                            {
                                col.Item().Table(table =>
                                {
                                    table.ColumnsDefinition(c =>
                                    {
                                        c.ConstantColumn(150);
                                        c.ConstantColumn(70);
                                        c.ConstantColumn(80);
                                        c.ConstantColumn(90);
                                    });

                                    table.Header(h =>
                                    {
                                        h.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("Product").Bold();
                                        h.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("Qty").Bold();
                                        h.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("Unit Price").Bold();
                                        h.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("Total").Bold();
                                    });

                                    foreach (var s in sales)
                                    {
                                        table.Cell().Padding(5).Text(s.Product?.Name ?? "N/A");
                                        table.Cell().Padding(5).Text(s.Quantity.ToString());
                                        table.Cell().Padding(5).Text($"{s.Product?.Price:C}");
                                        table.Cell().Padding(5).Text($"{(s.Quantity * (s.Product?.Price ?? 0)):C}");
                                    }

                                    table.Footer(f =>
                                    {
                                        f.Cell().ColumnSpan(3).BorderTop(1).BorderColor(Colors.Grey.Medium)
                                            .PaddingTop(5).Text("Total Sales:").Bold();
                                        f.Cell().BorderTop(1).BorderColor(Colors.Grey.Medium)
                                            .PaddingTop(5).Text($"{totalSales:C}").Bold();
                                    });
                                });
                            }
                            else
                            {
                                col.Item().Text("No sales found for this date.").Italic().FontSize(12);
                            }
                        });

                        // Footer
                        page.Footer().AlignCenter().Text(x =>
                        {
                            x.Span("Page ");
                            x.CurrentPageNumber();
                            x.Span(" of ");
                            x.TotalPages();
                        });
                    });
                });

                var pdfBytes = document.GeneratePdf();
                var fileName = $"DailySales_{targetDate:yyyyMMdd}.pdf";

                return File(pdfBytes, "application/pdf", fileName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating Daily Sales PDF");
                TempData["ErrorMessage"] = "⚠️ Error generating PDF.";
                return RedirectToAction(nameof(DailySales));
            }
        }
    }
}
