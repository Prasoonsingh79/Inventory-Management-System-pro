using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InventoryManagementWeb.Data;
using InventoryManagementWeb.Models;
using Microsoft.AspNetCore.Authorization;
using System.IO;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Rendering;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using InventoryManagementWeb.Documents;
using System;
using System.Linq;
using System.Collections.Generic;

[Authorize]
public class InvoicesController : Controller
{
    private readonly ILogger<InvoicesController> _logger;
    private readonly ApplicationDbContext _context;

    public InvoicesController(ApplicationDbContext context, ILogger<InvoicesController> logger)
    {
        _context = context;
        _logger = logger;
    }

    // List all invoices
    public IActionResult Index()
    {
        try
        {
            var invoices = _context.Invoices
                .Include(i => i.Customer)
                .Include(i => i.InvoiceItems)
                    .ThenInclude(ii => ii.Product)
                .AsNoTracking()
                .ToList();

            return View(invoices);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving invoices");
            return StatusCode(500, "An error occurred while retrieving invoices.");
        }
    }

    // Create Invoice (GET)
    public IActionResult Create()
    {
        try
        {
            ViewBag.Customers = _context.Customers.AsNoTracking().ToList();
            ViewBag.Products = _context.Products.AsNoTracking().ToList();
            return View();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading create invoice page");
            return StatusCode(500, "An error occurred while loading the create page.");
        }
    }

    // Create Invoice (POST)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(int customerId, List<int> productIds, List<int> quantities)
    {
        try
        {
            if (productIds == null || quantities == null || productIds.Count != quantities.Count)
            {
                ModelState.AddModelError("", "Invalid product selection.");
                return RedirectToAction("Create");
            }

            using var transaction = _context.Database.BeginTransaction();

            try
            {
                var invoice = new Invoice
                {
                    CustomerId = customerId,
                    Date = DateTime.Now
                };

                _context.Invoices.Add(invoice);
                _context.SaveChanges();

                for (int i = 0; i < productIds.Count; i++)
                {
                    var product = _context.Products.Find(productIds[i]);
                    if (product == null || quantities[i] <= 0) continue;

                    if (product.Quantity < quantities[i])
                    {
                        ModelState.AddModelError("", $"{product.Name} has insufficient stock.");
                        transaction.Rollback();
                        return RedirectToAction("Create");
                    }

                    var item = new InvoiceItem
                    {
                        InvoiceId = invoice.InvoiceId,
                        ProductId = product.ProductId,
                        Quantity = quantities[i],
                        TotalPrice = product.Price * quantities[i]
                    };

                    product.Quantity -= quantities[i];
                    _context.InvoiceItems.Add(item);
                }

                _context.SaveChanges();
                transaction.Commit();
                return RedirectToAction("Index");
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating invoice");
            ModelState.AddModelError("", "An error occurred while creating the invoice. Please try again.");
            return RedirectToAction("Create");
        }
    }

    // Invoice Details
    public IActionResult Details(int id)
    {
        try
        {
            var invoice = _context.Invoices
                .Include(i => i.Customer)
                .Include(i => i.InvoiceItems)
                    .ThenInclude(ii => ii.Product)
                .AsNoTracking()
                .FirstOrDefault(i => i.InvoiceId == id);

            if (invoice == null)
            {
                _logger.LogWarning("Invoice {InvoiceId} not found", id);
                return NotFound();
            }

            return View(invoice);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving invoice details for ID {InvoiceId}", id);
            return StatusCode(500, "An error occurred while retrieving invoice details.");
        }
    }

    // Export Invoice CSV
    public IActionResult Export(int id)
    {
        try
        {
            var invoice = _context.Invoices
                .Include(i => i.InvoiceItems)
                    .ThenInclude(ii => ii.Product)
                .Include(i => i.Customer)
                .AsNoTracking()
                .FirstOrDefault(i => i.InvoiceId == id);

            if (invoice == null)
            {
                _logger.LogWarning("Invoice {InvoiceId} not found for CSV export", id);
                return NotFound();
            }

            var csv = "Product,Quantity,Unit Price,Total Price\n";
            foreach (var item in invoice.InvoiceItems)
            {
                csv += $"\"{item.Product?.Name?.Replace("\"", "\"\"")}\","
                     + $"{item.Quantity},"
                     + $"${item.Product?.Price:N2},"
                     + $"${item.TotalPrice:N2}\n";
            }

            return File(System.Text.Encoding.UTF8.GetBytes(csv), "text/csv", $"Invoice_{id}.csv");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating CSV for invoice {InvoiceId}", id);
            return StatusCode(500, "An error occurred while generating the CSV file.");
        }
    }

    // Export PDF
    public async Task<IActionResult> ExportPDF(int id)
    {
        try
        {
            _logger.LogInformation("Starting PDF generation for invoice {InvoiceId}", id);
            
            var invoice = await _context.Invoices
                .Include(i => i.Customer)
                .Include(i => i.InvoiceItems)
                    .ThenInclude(ii => ii.Product)
                .AsNoTracking()
                .FirstOrDefaultAsync(i => i.InvoiceId == id);

            if (invoice == null)
            {
                _logger.LogWarning("Invoice {InvoiceId} not found for PDF export", id);
                return NotFound($"Invoice with ID {id} not found.");
            }

            if (invoice.InvoiceItems == null || !invoice.InvoiceItems.Any())
            {
                _logger.LogWarning("No items found for invoice {InvoiceId}", id);
                return BadRequest("Cannot generate PDF: Invoice has no items.");
            }

            _logger.LogInformation("Found {ItemCount} items in invoice {InvoiceId}", 
                invoice.InvoiceItems.Count, id);

            try
            {
                // Initialize QuestPDF
                QuestPDF.Settings.License = LicenseType.Community;
                
                _logger.LogDebug("Creating InvoiceDocument for invoice {InvoiceId}", id);
                var document = new InvoiceDocument(invoice);
                
                _logger.LogDebug("Generating PDF bytes for invoice {InvoiceId}", id);
                var pdfBytes = document.GeneratePdf();
                
                if (pdfBytes == null || pdfBytes.Length == 0)
                {
                    throw new InvalidOperationException("Generated PDF is empty");
                }
                
                _logger.LogInformation("Successfully generated {FileSize} bytes PDF for invoice {InvoiceId}", 
                    pdfBytes.Length, id);
                    
                return File(pdfBytes, "application/pdf", $"Invoice_{id}.pdf");
            }
            catch (Exception docEx)
            {
                _logger.LogError(docEx, "Document generation failed for invoice {InvoiceId}", id);
                throw;
            }
        }
        catch (Exception ex)
        {
            var errorId = Guid.NewGuid().ToString();
            _logger.LogError(ex, "Error {ErrorId} generating PDF for invoice {InvoiceId}", errorId, id);
            
            if (Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Development")
            {
                return StatusCode(500, $@"
                    <h3>PDF Generation Error {errorId}</h3>
                    <p><strong>Message:</strong> {ex.Message}</p>
                    <p><strong>Type:</strong> {ex.GetType().Name}</p>
                    <pre>{ex.StackTrace}</pre>
                    {(ex.InnerException != null ? $@"
                    <h4>Inner Exception:</h4>
                    <p><strong>Message:</strong> {ex.InnerException.Message}</p>
                    <p><strong>Type:</strong> {ex.InnerException.GetType().Name}</p>
                    <pre>{ex.InnerException.StackTrace}</pre>
                    " : "")}
                ");
            }
            
            return StatusCode(500, "An error occurred while generating the PDF. Please try again later.");
        }
    }
}