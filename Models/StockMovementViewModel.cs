using System.ComponentModel.DataAnnotations;

namespace InventoryTracker.Models;

public class StockMovementViewModel
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = "";
    public string Sku { get; set; } = "";
    public int QuantityOnHand { get; set; }

    [Display(Name = "Transaction type")]
    public TransactionType TransactionType { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1.")]
    public int Quantity { get; set; } = 1;

    [StringLength(250)]
    public string? Notes { get; set; }
}