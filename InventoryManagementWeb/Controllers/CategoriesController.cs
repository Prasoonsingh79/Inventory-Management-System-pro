using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InventoryManagementWeb.Data;
using InventoryManagementWeb.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace InventoryManagementWeb.Controllers
{
    [Authorize]
    public class CategoriesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CategoriesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Add default categories if none exist
        private async Task InitializeDefaultCategories()
        {
            if (!_context.Categories.Any())
            {
                var defaultCategories = new List<Category>
                {
                    new Category { Name = "Electronics", Description = "Electronic devices and components" },
                    new Category { Name = "Clothing", Description = "Apparel and fashion items" },
                    new Category { Name = "Books", Description = "Books and publications" },
                    new Category { Name = "Home & Kitchen", Description = "Home appliances and kitchenware" },
                    new Category { Name = "Sports & Outdoors", Description = "Sports equipment and outdoor gear" },
                    new Category { Name = "Beauty & Personal Care", Description = "Beauty and personal care products" },
                    new Category { Name = "Toys & Games", Description = "Toys and games for all ages" },
                    new Category { Name = "Office Supplies", Description = "Office and school supplies" }
                };

                _context.Categories.AddRange(defaultCategories);
                await _context.SaveChangesAsync();
            }
        }

        // ✅ GET: Categories
        public async Task<IActionResult> Index()
        {
            await InitializeDefaultCategories();
            
            var categories = await _context.Categories
                .Include(c => c.Products)
                .AsNoTracking()
                .OrderBy(c => c.Name)
                .ToListAsync();

            return View(categories);
        }

        // ✅ GET: Categories/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var category = await _context.Categories
                .Include(c => c.Products)
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.CategoryId == id);

            if (category == null)
                return NotFound();

            ViewBag.CategoryId = id;
            return View(category);
        }

        // ✅ GET: Categories/Create
        public IActionResult Create()
        {
            return View(new Category());
        }

        // ✅ POST: Categories/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CategoryId,Name,Description")] Category category)
        {
            if (!ModelState.IsValid)
                return View(category);

            _context.Add(category);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"✅ Category '{category.Name}' created successfully!";
            return RedirectToAction(nameof(Index));
        }

        // ✅ GET: Categories/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var category = await _context.Categories.FindAsync(id);
            if (category == null)
                return NotFound();

            return View(category);
        }

        // ✅ POST: Categories/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("CategoryId,Name,Description")] Category category)
        {
            if (id != category.CategoryId)
                return NotFound();

            if (!ModelState.IsValid)
                return View(category);

            try
            {
                _context.Update(category);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"✅ Category '{category.Name}' updated successfully!";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await CategoryExists(category.CategoryId))
                    return NotFound();
                else
                    throw;
            }

            return RedirectToAction(nameof(Index));
        }

        // ✅ GET: Categories/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var category = await _context.Categories
                .Include(c => c.Products)
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.CategoryId == id);

            if (category == null)
                return NotFound();

            if (category.Products.Any())
            {
                TempData["ErrorMessage"] = $"⚠️ Cannot delete '{category.Name}' because it has linked products. Please reassign or delete products first.";
                return RedirectToAction(nameof(Index));
            }

            return View(category);
        }

        // POST: Categories/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var category = await _context.Categories
                .Include(c => c.Products)
                .FirstOrDefaultAsync(c => c.CategoryId == id);

            if (category == null)
            {
                TempData["ErrorMessage"] = "Category not found.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                // Check if category has products
                if (category.Products != null && category.Products.Any())
                {
                    // Delete all products in this category
                    _context.Products.RemoveRange(category.Products);
                }

                _context.Categories.Remove(category);
                await _context.SaveChangesAsync();
                
                TempData["SuccessMessage"] = $"Category '{category.Name}' and all its products have been deleted successfully.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"An error occurred while deleting the category: {ex.Message}";
            }
            
            return RedirectToAction(nameof(Index));
        }

        // Helper: Check existence
        private async Task<bool> CategoryExists(int id)
        {
            return await _context.Categories.AnyAsync(e => e.CategoryId == id);
        }
    }
}
