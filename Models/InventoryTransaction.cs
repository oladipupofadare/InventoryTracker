using System.ComponentModel.DataAnnotations;

namespace InventoryTracker.Models;

public enum TransactionType
{
    Inbound,
    Outbound
}

public class InventoryTransaction
{
    public int Id { get; set; }

    public int ProductId { get; set; }

    public Product? Product { get; set; }

    [Required]
    [Display(Name = "Transaction type")]
    public TransactionType TransactionType { get; set; }

    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }

    [Display(Name = "Transaction date")]
    public DateTime TransactionDate { get; set; } = DateTime.UtcNow;

    [StringLength(250)]
    public string? Notes { get; set; }
}