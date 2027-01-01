namespace InventoryTracker.Models;

public class DashboardViewModel
{
    public int TotalProducts { get; set; }
    public int TotalUnits { get; set; }
    public decimal TotalStockValue { get; set; }
    public int LowStockCount { get; set; }
    public List<Product> LowStockProducts { get; set; } = new();
}