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

        // Saare products ki list
        public async Task<IActionResult> Index()
        {
            var products = await _context.Products
                .Include(p => p.Variations)
                .OrderByDescending(p => p.ProductId)
                .ToListAsync();

            return View(products);
        }

        [HttpGet]
        public IActionResult Create()
        {
            // Form mein ek variation ki jagah pehle se tayyar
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
    }
}