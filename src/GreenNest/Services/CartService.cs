using GreenNest.Data;
using GreenNest.Models;
using Microsoft.EntityFrameworkCore;

namespace GreenNest.Services;

public interface ICartService
{
    Task<ShoppingCart> GetOrCreateAsync(string userId);
    Task<ShoppingCart> GetWithItemsAsync(string userId);
    Task AddAsync(string userId, int productId, int quantity);
    Task UpdateQuantityAsync(string userId, int cartItemId, int quantity);
    Task RemoveAsync(string userId, int cartItemId);
    Task<int> CountAsync(string userId);
}
public class CartService : ICartService
{
    private readonly ApplicationDbContext _db;
    public CartService(ApplicationDbContext db) => _db = db;
    public async Task<ShoppingCart> GetOrCreateAsync(string userId)
    {
        var cart = await _db.ShoppingCarts.FirstOrDefaultAsync(c => c.UserId == userId);
        if (cart == null) { cart = new ShoppingCart { UserId = userId }; _db.ShoppingCarts.Add(cart); await _db.SaveChangesAsync(); }
        return cart;
    }
    public async Task<ShoppingCart> GetWithItemsAsync(string userId)
    {
        var cart = await GetOrCreateAsync(userId);
        return await _db.ShoppingCarts.Include(c => c.Items).ThenInclude(i => i.Product).ThenInclude(p => p.Category)
            .FirstAsync(c => c.Id == cart.Id);
    }
    public async Task AddAsync(string userId, int productId, int quantity)
    {
        var product = await _db.Products.FirstOrDefaultAsync(p => p.Id == productId && p.IsActive)
            ?? throw new InvalidOperationException("Product not found or unavailable.");
        var cart = await GetOrCreateAsync(userId);
        var item = await _db.CartItems.FirstOrDefaultAsync(i => i.ShoppingCartId == cart.Id && i.ProductId == productId);
        var wanted = (item?.Quantity ?? 0) + quantity;
        var error = StoreLogic.ValidateQuantity(wanted, product.StockQuantity);
        if (error != null) throw new InvalidOperationException(error);
        if (item == null) _db.CartItems.Add(new CartItem { ShoppingCartId = cart.Id, ProductId = productId, Quantity = quantity });
        else item.Quantity = wanted;
        cart.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
    }
    public async Task UpdateQuantityAsync(string userId, int cartItemId, int quantity)
    {
        var item = await _db.CartItems.Include(i => i.Product).Include(i => i.ShoppingCart)
            .FirstOrDefaultAsync(i => i.Id == cartItemId && i.ShoppingCart.UserId == userId)
            ?? throw new InvalidOperationException("Cart item not found.");
        if (quantity <= 0) { _db.CartItems.Remove(item); }
        else
        {
            var error = StoreLogic.ValidateQuantity(quantity, item.Product.StockQuantity);
            if (error != null) throw new InvalidOperationException(error);
            item.Quantity = quantity;
        }
        await _db.SaveChangesAsync();
    }
    public async Task RemoveAsync(string userId, int cartItemId)
    {
        var item = await _db.CartItems.Include(i => i.ShoppingCart)
            .FirstOrDefaultAsync(i => i.Id == cartItemId && i.ShoppingCart.UserId == userId);
        if (item != null) { _db.CartItems.Remove(item); await _db.SaveChangesAsync(); }
    }
    public async Task<int> CountAsync(string userId) =>
        await _db.CartItems.Where(i => i.ShoppingCart.UserId == userId).SumAsync(i => (int?)i.Quantity) ?? 0;
}
