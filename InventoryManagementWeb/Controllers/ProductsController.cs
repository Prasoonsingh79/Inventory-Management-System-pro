// using System;
// using System.Collections.Generic;
// using System.Linq;
// using System.Threading.Tasks;
// using Microsoft.AspNetCore.Mvc;
// using Microsoft.AspNetCore.Mvc.Rendering;
// using Microsoft.EntityFrameworkCore;
// using InventoryManagementWeb.Data;
// using InventoryManagementWeb.Models;
// using Microsoft.AspNetCore.Authorization;

// namespace InventoryManagementWeb.Controllers
// {
//     [Authorize]
//     public class ProductsController : Controller
//     {
//         private readonly ApplicationDbContext _context;

//         public ProductsController(ApplicationDbContext context)
//         {
//             _context = context;
//         }

//         // GET: Products
//         public async Task<IActionResult> Index()
//         {
//             return View(await _context.Products.ToListAsync());
//         }

//         // GET: Products/Details/5
//         public async Task<IActionResult> Details(int? id)
//         {
//             if (id == null)
//             {
//                 return NotFound();
//             }

//             var product = await _context.Products
//                 .FirstOrDefaultAsync(m => m.ProductId == id);
//             if (product == null)
//             {
//                 return NotFound();
//             }

//             return View(product);
//         }

//         // GET: Products/Create
//         public async Task<IActionResult> Create()
//         {
//             // Get all categories ordered by name
//             var categories = await _context.Categories
//                 .OrderBy(c => c.Name)
//                 .Select(c => new { c.CategoryId, c.Name })
//                 .ToListAsync();

//             // Create a SelectList for the dropdown
//             ViewBag.CategoryId = new SelectList(categories, "CategoryId", "Name");
            
//             return View();
//         }
//         public IActionResult Search(string keyword)
//         {
//             var products = _context.Products
//                 .Where(p => p.Name.Contains(keyword))
//                 .ToList();
//             return View("Index", products);
//         }

//         // POST: Products/Create
//         // To protect from overposting attacks, enable the specific properties you want to bind to.
//         // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
//         [HttpPost]
//         [ValidateAntiForgeryToken]
//         public async Task<IActionResult> Create([Bind("ProductId,Name,Price,Quantity,CategoryId")] Product product)
//         {
//             if (ModelState.IsValid)
//             {
//                 _context.Add(product);
//                 await _context.SaveChangesAsync();
//                 return RedirectToAction(nameof(Index));
//             }
//             return View(product);
//         }

//         // GET: Products/Edit/5
//         public async Task<IActionResult> Edit(int? id)
//         {
//             if (id == null)
//             {
//                 return NotFound();
//             }

//             var product = await _context.Products.FindAsync(id);
//             if (product == null)
//             {
//                 return NotFound();
//             }
//             return View(product);
//         }

//         // POST: Products/Edit/5
//         // To protect from overposting attacks, enable the specific properties you want to bind to.
//         // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
//         [HttpPost]
//         [ValidateAntiForgeryToken]
//         public async Task<IActionResult> Edit(int id, [Bind("ProductId,Name,Price,Quantity")] Product product)
//         {
//             if (id != product.ProductId)
//             {
//                 return NotFound();
//             }

//             if (ModelState.IsValid)
//             {
//                 try
//                 {
//                     _context.Update(product);
//                     await _context.SaveChangesAsync();
//                 }
//                 catch (DbUpdateConcurrencyException)
//                 {
//                     if (!ProductExists(product.ProductId))
//                     {
//                         return NotFound();
//                     }
//                     else
//                     {
//                         throw;
//                     }
//                 }
//                 return RedirectToAction(nameof(Index));
//             }
//             return View(product);
//         }

//         // GET: Products/Delete/5
//         public async Task<IActionResult> Delete(int? id)
//         {
//             if (id == null)
//             {
//                 return NotFound();
//             }

//             var product = await _context.Products
//                 .FirstOrDefaultAsync(m => m.ProductId == id);
//             if (product == null)
//             {
//                 return NotFound();
//             }

//             return View(product);
//         }

//         // POST: Products/Delete/5
//         [HttpPost, ActionName("Delete")]
//         [ValidateAntiForgeryToken]
//         public async Task<IActionResult> DeleteConfirmed(int id)
//         {
//             var product = await _context.Products.FindAsync(id);
//             if (product != null)
//             {
//                 _context.Products.Remove(product);
//             }

//             await _context.SaveChangesAsync();
//             return RedirectToAction(nameof(Index));
//         }

//         private bool ProductExists(int id)
//         {
//             return _context.Products.Any(e => e.ProductId == id);
//         }
//     }
// }


using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using InventoryManagementWeb.Data;
using InventoryManagementWeb.Models;
using Microsoft.AspNetCore.Authorization;

namespace InventoryManagementWeb.Controllers
{
    [Authorize]
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProductsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Products
        public async Task<IActionResult> Index()
        {
            return View(await _context.Products
                .Include(p => p.Category)
                .ToListAsync());
        }

        // GET: Products/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(m => m.ProductId == id);
                
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // GET: Products/Create
        public async Task<IActionResult> Create()
        {
            // Get all categories ordered by name
            var categories = await _context.Categories
                .OrderBy(c => c.Name)
                .Select(c => new { c.CategoryId, c.Name })
                .ToListAsync();

            // Create a SelectList for the dropdown
            ViewBag.CategoryId = new SelectList(categories, "CategoryId", "Name");
            
            return View();
        }

        public IActionResult Search(string keyword)
        {
            var products = _context.Products
                .Include(p => p.Category)
                .Where(p => p.Name.Contains(keyword) || 
                           p.Category.Name.Contains(keyword))
                .ToList();
            return View("Index", products);
        }

        // POST: Products/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ProductId,Name,Description,Price,Quantity,CategoryId")] Product product)
        {
            if (ModelState.IsValid)
            {
                _context.Add(product);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Product created successfully!";
                return RedirectToAction(nameof(Index));
            }
            
            // If we got this far, something failed; repopulate the categories
            var categories = await _context.Categories
                .OrderBy(c => c.Name)
                .Select(c => new { c.CategoryId, c.Name })
                .ToListAsync();
                
            ViewBag.CategoryId = new SelectList(categories, "CategoryId", "Name", product.CategoryId);
            
            return View(product);
        }

        // GET: Products/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            // Get categories for dropdown
            var categories = await _context.Categories
                .OrderBy(c => c.Name)
                .Select(c => new { c.CategoryId, c.Name })
                .ToListAsync();
                
            ViewBag.CategoryId = new SelectList(categories, "CategoryId", "Name", product.CategoryId);
            
            return View(product);
        }

        // POST: Products/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ProductId,Name,Description,Price,Quantity,CategoryId")] Product product)
        {
            if (id != product.ProductId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(product);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Product updated successfully!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProductExists(product.ProductId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            
            // If we got this far, something failed; repopulate the categories
            var categories = await _context.Categories
                .OrderBy(c => c.Name)
                .Select(c => new { c.CategoryId, c.Name })
                .ToListAsync();
                
            ViewBag.CategoryId = new SelectList(categories, "CategoryId", "Name", product.CategoryId);
            
            return View(product);
        }

        // GET: Products/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(m => m.ProductId == id);
                
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // POST: Products/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _context.Products.FindAsync(id);
                
            if (product == null)
            {
                TempData["ErrorMessage"] = "Product not found.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
                
                TempData["SuccessMessage"] = $"Product '{product.Name}' has been deleted successfully.";
            }
            catch (DbUpdateException ex) when (ex.InnerException?.Message?.Contains("FK_") == true)
            {
                TempData["ErrorMessage"] = "Cannot delete this product because it is being used in sales.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"An error occurred while deleting the product: {ex.Message}";
            }
            
            return RedirectToAction(nameof(Index));
        }

        private bool ProductExists(int id)
        {
            return _context.Products.Any(e => e.ProductId == id);
        }
    } // This closes the ProductsController class
} // This closes the namespace