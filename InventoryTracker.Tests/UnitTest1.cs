using Xunit;
using InventoryTracker.Models;

namespace InventoryTracker.Tests;

public class ProductTests
{
    [Fact]
    public void IsLowStock_WhenQuantityEqualsReorderLevel_ReturnsTrue()
    {
        var product = new Product { QuantityOnHand = 5, ReorderLevel = 5 };
        Assert.True(product.IsLowStock);
    }

    [Fact]
    public void IsLowStock_WhenQuantityAboveReorderLevel_ReturnsFalse()
    {
        var product = new Product { QuantityOnHand = 11, ReorderLevel = 5 };
        Assert.False(product.IsLowStock);
    }

    [Fact]
    public void StockValue_MultipliesQuantityByUnitPrice()
    {
        var product = new Product { QuantityOnHand = 50, UnitPrice = 2.50m };
        Assert.Equal(125.00m, product.StockValue);
    }
}