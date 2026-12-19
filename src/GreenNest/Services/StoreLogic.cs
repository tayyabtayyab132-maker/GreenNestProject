using System.Text.RegularExpressions;

namespace GreenNest.Services;

/// Pure business rules, unit-tested without a database.
public static class StoreLogic
{
    public const decimal FreeDeliveryThreshold = 5000m;
    public const decimal StandardDeliveryFee = 350m;
    public static decimal DeliveryFee(decimal subtotal) =>
        subtotal <= 0 || subtotal >= FreeDeliveryThreshold ? 0m : StandardDeliveryFee;
    public static decimal LineTotal(decimal unitPrice, int quantity) =>
        quantity <= 0 ? 0m : unitPrice * quantity;
    public static decimal CartSubtotal(IEnumerable<(decimal UnitPrice, int Quantity)> lines) =>
        lines.Sum(l => LineTotal(l.UnitPrice, l.Quantity));
    public static bool IsAvailable(bool isActive, int stock) => isActive && stock > 0;
    public static string? ValidateQuantity(int quantity, int stock)
    {
        if (quantity <= 0) return "Quantity must be at least 1.";
        if (stock <= 0) return "This product is out of stock.";
        if (quantity > stock) return $"Only {stock} item(s) are available in stock.";
        return null;
    }
    public static bool CanReview(bool hasPurchased, bool alreadyReviewed) => hasPurchased && !alreadyReviewed;
    public static bool IsValidRating(int rating) => rating is >= 1 and <= 5;
    public static string GenerateOrderNumber(DateTime utcNow, int randomPart) =>
        $"GN-{utcNow:yyyyMMdd}-{Math.Abs(randomPart) % 1000000:D6}";
    public static string Slugify(string value)
    {
        var s = Regex.Replace(value.Trim().ToLowerInvariant(), "[^a-z0-9]+", "-").Trim('-');
        return string.IsNullOrEmpty(s) ? "item" : s;
    }
    public static bool IsAdminRole(string? role) => string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase);
}
