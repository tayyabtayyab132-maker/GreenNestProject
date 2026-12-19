using GreenNest.Models;
using GreenNest.Services;
using Xunit;

namespace GreenNest.Tests;

public class StoreLogicTests
{
    [Fact] public void DeliveryFee_FreeAboveThreshold() =>
        Assert.Equal(0m, StoreLogic.DeliveryFee(5000m));
    [Fact] public void DeliveryFee_ChargedBelowThreshold() =>
        Assert.Equal(350m, StoreLogic.DeliveryFee(4999m));
    [Fact] public void CartSubtotal_SumsLines() =>
        Assert.Equal(3499m + 2 * 899m, StoreLogic.CartSubtotal(new[] { (3499m, 1), (899m, 2) }));
    [Fact] public void Availability_RequiresActiveAndStock()
    {
        Assert.True(StoreLogic.IsAvailable(true, 3));
        Assert.False(StoreLogic.IsAvailable(true, 0));
        Assert.False(StoreLogic.IsAvailable(false, 3));
    }
    [Theory]
    [InlineData(0, 10)] [InlineData(-1, 10)] [InlineData(11, 10)] [InlineData(1, 0)]
    public void ValidateQuantity_RejectsInvalid(int qty, int stock) =>
        Assert.NotNull(StoreLogic.ValidateQuantity(qty, stock));
    [Fact] public void ValidateQuantity_AcceptsWithinStock() =>
        Assert.Null(StoreLogic.ValidateQuantity(3, 10));
    [Fact] public void ReviewEligibility_RequiresPurchaseAndNoDuplicate()
    {
        Assert.True(StoreLogic.CanReview(true, false));
        Assert.False(StoreLogic.CanReview(false, false));
        Assert.False(StoreLogic.CanReview(true, true));
    }
    [Theory] [InlineData(0)] [InlineData(6)] public void Rating_RejectsOutOfRange(int r) =>
        Assert.False(StoreLogic.IsValidRating(r));
    [Fact] public void OrderNumber_HasGreenNestFormat() =>
        Assert.Matches(@"^GN-\d{8}-\d{6}$", StoreLogic.GenerateOrderNumber(new DateTime(2026,12,16), 42));
    [Fact] public void Slugify_NormalizesNames() =>
        Assert.Equal("monstera-deliciosa", StoreLogic.Slugify("  Monstera   Deliciosa! "));
    [Fact] public void AdminRole_CheckIsCaseInsensitive()
    {
        Assert.True(StoreLogic.IsAdminRole("admin"));
        Assert.False(StoreLogic.IsAdminRole("Customer"));
    }
    [Fact] public void OrderItem_LineTotalUsesSnapshotPrice()
    {
        var item = new OrderItem { ProductName = "Monstera", UnitPrice = 3499m, Quantity = 2 };
        Assert.Equal(6998m, item.LineTotal);
    }
    [Fact] public void Product_InStockReflectsAvailability()
    {
        Assert.True(new Product { IsActive = true, StockQuantity = 1 }.InStock);
        Assert.False(new Product { IsActive = true, StockQuantity = 0 }.InStock);
    }
}
