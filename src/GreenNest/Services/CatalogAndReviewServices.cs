using GreenNest.Data;
using GreenNest.Models;
using Microsoft.EntityFrameworkCore;

namespace GreenNest.Services;

public record ShopQuery(string? Search, int? CategoryId, string? Sort, string? Sunlight,
    string? Difficulty, string? Suitability, int Page = 1, int PageSize = 9);
public record PagedProducts(List<Product> Items, int TotalCount, int Page, int PageSize)
{ public int TotalPages => Math.Max(1, (int)Math.Ceiling(TotalCount / (double)PageSize)); }

public interface ICatalogService
{
    Task<PagedProducts> SearchAsync(ShopQuery q);
    Task<Product?> GetBySlugAsync(string slug);
}
public class CatalogService : ICatalogService
{
    private readonly ApplicationDbContext _db;
    public CatalogService(ApplicationDbContext db) => _db = db;
    public async Task<PagedProducts> SearchAsync(ShopQuery q)
    {
        var query = _db.Products.Include(p => p.Category).Include(p => p.Reviews)
            .Where(p => p.IsActive && p.Category.IsActive);
        if (!string.IsNullOrWhiteSpace(q.Search))
            query = query.Where(p => p.Name.Contains(q.Search) || p.Description.Contains(q.Search));
        if (q.CategoryId.HasValue) query = query.Where(p => p.CategoryId == q.CategoryId);
        if (!string.IsNullOrWhiteSpace(q.Sunlight)) query = query.Where(p => p.Sunlight == q.Sunlight);
        if (!string.IsNullOrWhiteSpace(q.Difficulty)) query = query.Where(p => p.Difficulty == q.Difficulty);
        if (!string.IsNullOrWhiteSpace(q.Suitability)) query = query.Where(p => p.Suitability == q.Suitability || p.Suitability == "Both");
        query = q.Sort switch
        {
            "price-asc" => query.OrderBy(p => p.Price),
            "price-desc" => query.OrderByDescending(p => p.Price),
            "name" => query.OrderBy(p => p.Name),
            _ => query.OrderByDescending(p => p.IsBestSeller).ThenByDescending(p => p.CreatedAt)
        };
        var total = await query.CountAsync();
        var page = Math.Max(1, q.Page);
        var items = await query.Skip((page - 1) * q.PageSize).Take(q.PageSize).ToListAsync();
        return new PagedProducts(items, total, page, q.PageSize);
    }
    public Task<Product?> GetBySlugAsync(string slug) =>
        _db.Products.Include(p => p.Category)
            .Include(p => p.Reviews.Where(r => r.IsApproved)).ThenInclude(r => r.User)
            .FirstOrDefaultAsync(p => p.Slug == slug && p.IsActive);
}

public interface IReviewService
{
    Task<bool> HasPurchasedAsync(string userId, int productId);
    Task AddAsync(string userId, int productId, int rating, string? title, string comment);
}
public class ReviewService : IReviewService
{
    private readonly ApplicationDbContext _db;
    public ReviewService(ApplicationDbContext db) => _db = db;
    public Task<bool> HasPurchasedAsync(string userId, int productId) =>
        _db.OrderItems.AnyAsync(i => i.ProductId == productId && i.Order.UserId == userId
            && i.Order.Status != OrderStatus.Cancelled);
    public async Task AddAsync(string userId, int productId, int rating, string? title, string comment)
    {
        if (!StoreLogic.IsValidRating(rating)) throw new InvalidOperationException("Rating must be between 1 and 5.");
        var purchased = await HasPurchasedAsync(userId, productId);
        var already = await _db.Reviews.AnyAsync(r => r.UserId == userId && r.ProductId == productId);
        if (!StoreLogic.CanReview(purchased, already))
            throw new InvalidOperationException(purchased
                ? "You have already reviewed this product."
                : "Only customers who purchased this product can review it.");
        var orderId = await _db.OrderItems.Where(i => i.ProductId == productId && i.Order.UserId == userId
                && i.Order.Status != OrderStatus.Cancelled)
            .OrderByDescending(i => i.Order.PlacedAt).Select(i => (int?)i.OrderId).FirstOrDefaultAsync();
        _db.Reviews.Add(new Review
        {
            UserId = userId, ProductId = productId, OrderId = orderId, Rating = rating,
            Title = title, Comment = comment, IsApproved = false // admin moderation first
        });
        await _db.SaveChangesAsync();
    }
}
