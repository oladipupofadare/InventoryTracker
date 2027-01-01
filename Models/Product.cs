using System.ComponentModel.DataAnnotations;

namespace InventoryTracker.Models;

public class Product
{
    public int Id { get; set; }

    [Required]
    [StringLength(50)]
    [Display(Name = "SKU")]
    public string Sku { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string Category { get; set; } = string.Empty;

    [Range(0, int.MaxValue)]
    [Display(Name = "Quantity on hand")]
    public int QuantityOnHand { get; set; }

    [Range(0, int.MaxValue)]
    [Display(Name = "Reorder level")]
    public int ReorderLevel { get; set; }

    [Range(0, 1000000)]
    [Display(Name = "Unit price")]
    public decimal UnitPrice { get; set; }

    public bool IsLowStock => QuantityOnHand <= ReorderLevel;

public decimal StockValue => QuantityOnHand * UnitPrice;
    public ICollection<InventoryTransaction> Transactions { get; set; }
        = new List<InventoryTransaction>();
}