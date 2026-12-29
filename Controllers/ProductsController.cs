using InventoryTracker.Data;
using InventoryTracker.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventoryTracker.Controllers;

public class ProductsController : Controller
{
    private readonly ApplicationDbContext _context;

    public ProductsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? search)
    {
        var products = _context.Products.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();

            products = products.Where(product =>
                product.Sku.ToLower().Contains(term) ||
                product.Name.ToLower().Contains(term) ||
                product.Category.ToLower().Contains(term));
        }

        ViewData["Search"] = search;

        return View(await products
            .OrderBy(product => product.Name)
            .ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var product = await _context.Products
            .FirstOrDefaultAsync(item => item.Id == id);

        return product is null ? NotFound() : View(product);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("Id,Sku,Name,Category,QuantityOnHand,ReorderLevel,UnitPrice")]
        Product product)
    {
        Normalize(product);

        if (await SkuExistsAsync(product.Sku))
        {
            ModelState.AddModelError(
                nameof(Product.Sku),
                "A product with this SKU already exists.");
        }

        if (!ModelState.IsValid)
        {
            return View(product);
        }

        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var product = await _context.Products.FindAsync(id);

        return product is null ? NotFound() : View(product);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("Id,Sku,Name,Category,QuantityOnHand,ReorderLevel,UnitPrice")]
        Product product)
    {
        if (id != product.Id)
        {
            return NotFound();
        }

        Normalize(product);

        if (await SkuExistsAsync(product.Sku, product.Id))
        {
            ModelState.AddModelError(
                nameof(Product.Sku),
                "A product with this SKU already exists.");
        }

        if (!ModelState.IsValid)
        {
            return View(product);
        }

        try
        {
            _context.Products.Update(product);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.Products.AnyAsync(item => item.Id == id))
            {
                return NotFound();
            }

            throw;
        }

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var product = await _context.Products
            .FirstOrDefaultAsync(item => item.Id == id);

        return product is null ? NotFound() : View(product);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var product = await _context.Products.FindAsync(id);

        if (product is not null)
        {
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task<bool> SkuExistsAsync(string sku, int? excludeId = null)
    {
        return await _context.Products.AnyAsync(product =>
            product.Sku == sku &&
            (excludeId == null || product.Id != excludeId));
    }

    private static void Normalize(Product product)
    {
        product.Sku = product.Sku.Trim().ToUpperInvariant();
        product.Name = product.Name.Trim();
        product.Category = product.Category.Trim();
    }
}