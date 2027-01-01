using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InventoryTracker.Data;
using InventoryTracker.Models;

namespace InventoryTracker.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var products = await _context.Products.ToListAsync();
        var lowStock = products
            .Where(p => p.QuantityOnHand <= p.ReorderLevel)
            .OrderBy(p => p.QuantityOnHand)
            .ToList();

        var model = new DashboardViewModel
        {
            TotalProducts = products.Count,
            TotalUnits = products.Sum(p => p.QuantityOnHand),
            TotalStockValue = products.Sum(p => p.QuantityOnHand * p.UnitPrice),
            LowStockCount = lowStock.Count,
            LowStockProducts = lowStock
        };

        return View(model);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}