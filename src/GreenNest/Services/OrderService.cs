using GreenNest.Data;
using GreenNest.Models;
using Microsoft.EntityFrameworkCore;

namespace GreenNest.Services;

public interface IOrderService
{
    Task<Order> PlaceOrderAsync(string userId, Address delivery);
    Task CancelAsync(int orderId, string? userId, bool isAdmin);
    Task UpdateStatusAsync(int orderId, OrderStatus status);
}
public class OrderService : IOrderService
{
    private readonly ApplicationDbContext _db;
    public OrderService(ApplicationDbContext db) => _db = db;

    public async Task<Order> PlaceOrderAsync(string userId, Address delivery)
    {
        var cart = await _db.ShoppingCarts.Include(c => c.Items).ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(c => c.UserId == userId);
        if (cart == null || cart.Items.Count == 0) throw new InvalidOperationException("Your cart is empty.");
        await using var tx = await _db.Database.BeginTransactionAsync();
        // Recalculate everything server-side from database values; never trust the browser.
        foreach (var item in cart.Items)
        {
            if (!item.Product.IsActive) throw new InvalidOperationException($"{item.Product.Name} is no longer available.");
            var error = StoreLogic.ValidateQuantity(item.Quantity, item.Product.StockQuantity);
            if (error != null) throw new InvalidOperationException($"{item.Product.Name}: {error}");
        }
        var subtotal = StoreLogic.CartSubtotal(cart.Items.Select(i => (i.Product.Price, i.Quantity)));
        var fee = StoreLogic.DeliveryFee(subtotal);
        string number;
        do { number = StoreLogic.GenerateOrderNumber(DateTime.UtcNow, Random.Shared.Next()); }
        while (await _db.Orders.AnyAsync(o => o.OrderNumber == number));
        var order = new Order
        {
            OrderNumber = number, UserId = userId,
            RecipientName = delivery.FullName, Phone = delivery.Phone, AddressLine = delivery.Line1,
            City = delivery.City, PostalCode = delivery.PostalCode,
            Subtotal = subtotal, DeliveryFee = fee, Total = subtotal + fee,
            Items = cart.Items.Select(i => new OrderItem
            {
                ProductId = i.ProductId, ProductName = i.Product.Name,
                UnitPrice = i.Product.Price, Quantity = i.Quantity
            }).ToList()
        };
        foreach (var item in cart.Items) item.Product.StockQuantity -= item.Quantity; // inventory reduction
        order.Payment = new Payment { Method = "Cash on Delivery", Status = PaymentStatus.Pending, Amount = order.Total };
        _db.Orders.Add(order);
        _db.CartItems.RemoveRange(cart.Items);
        await _db.SaveChangesAsync();
        await tx.CommitAsync();
        return order;
    }
    public async Task CancelAsync(int orderId, string? userId, bool isAdmin)
    {
        var order = await LoadAsync(orderId);
        if (!isAdmin && order.UserId != userId) throw new UnauthorizedAccessException("This order does not belong to you.");
        if (order.Status == OrderStatus.Cancelled) return;
        if (order.Status == OrderStatus.Delivered) throw new InvalidOperationException("Delivered orders cannot be cancelled.");
        await ApplyStatusAsync(order, OrderStatus.Cancelled);
    }
    public async Task UpdateStatusAsync(int orderId, OrderStatus status)
    {
        var order = await LoadAsync(orderId);
        await ApplyStatusAsync(order, status);
    }
    private async Task<Order> LoadAsync(int id) =>
        await _db.Orders.Include(o => o.Items).ThenInclude(i => i.Product).Include(o => o.Payment)
            .FirstOrDefaultAsync(o => o.Id == id) ?? throw new InvalidOperationException("Order not found.");
    private async Task ApplyStatusAsync(Order order, OrderStatus status)
    {
        if (order.Status == status) return;
        await using var tx = await _db.Database.BeginTransactionAsync();
        if (status == OrderStatus.Cancelled)
        {
            foreach (var i in order.Items) if (i.Product != null) i.Product.StockQuantity += i.Quantity; // restore
            if (order.Payment != null && order.Payment.Status != PaymentStatus.Paid) order.Payment.Status = PaymentStatus.Cancelled;
        }
        else if (order.Status == OrderStatus.Cancelled)
        {
            foreach (var i in order.Items)
            {
                if (i.Product == null) continue;
                var error = StoreLogic.ValidateQuantity(i.Quantity, i.Product.StockQuantity);
                if (error != null) throw new InvalidOperationException($"{i.ProductName}: {error}");
                i.Product.StockQuantity -= i.Quantity;
            }
            if (order.Payment != null) order.Payment.Status = PaymentStatus.Pending;
        }
        order.Status = status;
        if (status == OrderStatus.Delivered && order.Payment != null)
        { order.Payment.Status = PaymentStatus.Paid; order.Payment.PaidAt = DateTime.UtcNow; }
        await _db.SaveChangesAsync();
        await tx.CommitAsync();
    }
}
