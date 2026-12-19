using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using My_App.Data;
using My_App.Models;

namespace My_App.Controllers
{
    public class ProductController : Controller
    {
        private readonly AppDbContext _context;

        public ProductController(AppDbContext context)
        {
            _context = context;
        }

        // ---------- LIST ----------
        public async Task<IActionResult> Index()
        {
            var products = await _context.Products
                .Include(p => p.Variations)
                .OrderByDescending(p => p.ProductId)
                .ToListAsync();

            return View(products);
        }

        // ---------- ADD ----------
        [HttpGet]
        public IActionResult Create()
        {
            return View(new Product { Variations = { new ProductVariation() } });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product product)
        {
            if (!ModelState.IsValid)
            {
                return View(product);
            }

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Product added successfully";
            return RedirectToAction(nameof(Index));
        }

        // ---------- UPDATE ----------
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _context.Products
                .Include(p => p.Variations)
                .FirstOrDefaultAsync(p => p.ProductId == id);

            if (product == null) return NotFound();

            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Product model)
        {
            if (id != model.ProductId) return BadRequest();

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var product = await _context.Products
                .Include(p => p.Variations)
                .FirstOrDefaultAsync(p => p.ProductId == id);

            if (product == null) return NotFound();

            product.ProductName = model.ProductName.Trim();
            product.Description = model.Description;

            // Jo variations form se aayin, unhein database wali variations mein update karo
            foreach (var posted in model.Variations)
            {
                var existing = product.Variations
                    .FirstOrDefault(v => v.VariationId == posted.VariationId);

                if (existing != null)
                {
                    existing.VariationName = posted.VariationName.Trim();
                    existing.VariationValue = posted.VariationValue.Trim();
                    existing.Price = posted.Price;
                    existing.Stock = posted.Stock;
                }
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = "Product updated successfully";
            return RedirectToAction(nameof(Index));
        }

        // ---------- DELETE ----------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products
                .Include(p => p.Variations)
                .FirstOrDefaultAsync(p => p.ProductId == id);

            if (product != null)
            {
                _context.ProductVariations.RemoveRange(product.Variations);
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Product deleted";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}