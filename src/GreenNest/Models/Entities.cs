using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace GreenNest.Models;

public enum OrderStatus { Pending, Confirmed, Processing, Shipped, Delivered, Cancelled }
public enum PaymentStatus { Pending, Paid, Cancelled }

public class ApplicationUser : IdentityUser
{
    [MaxLength(100)] public string FullName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public CustomerProfile? Profile { get; set; }
    public ICollection<Address> Addresses { get; set; } = new List<Address>();
    public ICollection<Order> Orders { get; set; } = new List<Order>();
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
    public ShoppingCart? Cart { get; set; }
}
public class CustomerProfile
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;
    [MaxLength(100)] public string FullName { get; set; } = string.Empty;
    [MaxLength(30)] public string? Phone { get; set; }
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
public class Address
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;
    [Required, MaxLength(100)] public string FullName { get; set; } = string.Empty;
    [Required, MaxLength(30)] public string Phone { get; set; } = string.Empty;
    [Required, MaxLength(200)] public string Line1 { get; set; } = string.Empty;
    [Required, MaxLength(80)] public string City { get; set; } = string.Empty;
    [MaxLength(20)] public string? PostalCode { get; set; }
    [MaxLength(60)] public string Country { get; set; } = "Pakistan";
    public bool IsDefault { get; set; }
}
public class Category
{
    public int Id { get; set; }
    [Required, MaxLength(80)] public string Name { get; set; } = string.Empty;
    [Required, MaxLength(90)] public string Slug { get; set; } = string.Empty;
    [MaxLength(300)] public string? Description { get; set; }
    [MaxLength(300)] public string? ImageUrl { get; set; }
    public bool IsActive { get; set; } = true;
    public int SortOrder { get; set; }
    public ICollection<Product> Products { get; set; } = new List<Product>();
}
public class Product
{
    public int Id { get; set; }
    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;
    [Required, MaxLength(140)] public string Name { get; set; } = string.Empty;
    [Required, MaxLength(150)] public string Slug { get; set; } = string.Empty;
    [Required, MaxLength(2000)] public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal? CompareAtPrice { get; set; }
    public int StockQuantity { get; set; }
    [MaxLength(300)] public string? ImageUrl { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsFeatured { get; set; }
    public bool IsBestSeller { get; set; }
    // Plant-care signature attributes (null for non-plant products such as tools)
    [MaxLength(60)] public string? PlantType { get; set; }
    [MaxLength(60)] public string? Sunlight { get; set; }          // Low / Bright Indirect / Full Sun
    [MaxLength(60)] public string? WateringFrequency { get; set; } // e.g. Weekly, Every 2-3 weeks
    [MaxLength(30)] public string? Difficulty { get; set; }        // Beginner / Intermediate / Advanced
    [MaxLength(30)] public string? Suitability { get; set; }       // Indoor / Outdoor / Both
    [MaxLength(1000)] public string? CareInstructions { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
    public bool InStock => IsActive && StockQuantity > 0;
}
public class ShoppingCart
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public ICollection<CartItem> Items { get; set; } = new List<CartItem>();
}
public class CartItem
{
    public int Id { get; set; }
    public int ShoppingCartId { get; set; }
    public ShoppingCart ShoppingCart { get; set; } = null!;
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public int Quantity { get; set; }
}
public class Order
{
    public int Id { get; set; }
    [Required, MaxLength(30)] public string OrderNumber { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;
    // Delivery snapshot (history survives address edits/deletes)
    [Required, MaxLength(100)] public string RecipientName { get; set; } = string.Empty;
    [Required, MaxLength(30)] public string Phone { get; set; } = string.Empty;
    [Required, MaxLength(200)] public string AddressLine { get; set; } = string.Empty;
    [Required, MaxLength(80)] public string City { get; set; } = string.Empty;
    [MaxLength(20)] public string? PostalCode { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    public decimal Subtotal { get; set; }
    public decimal DeliveryFee { get; set; }
    public decimal Total { get; set; }
    public DateTime PlacedAt { get; set; } = DateTime.UtcNow;
    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
    public Payment? Payment { get; set; }
}
public class OrderItem
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;
    public int? ProductId { get; set; }
    public Product? Product { get; set; }
    [Required, MaxLength(140)] public string ProductName { get; set; } = string.Empty; // snapshot
    public decimal UnitPrice { get; set; } // snapshot
    public int Quantity { get; set; }
    public decimal LineTotal => UnitPrice * Quantity;
}
public class Payment
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;
    [MaxLength(40)] public string Method { get; set; } = "Cash on Delivery";
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
    public decimal Amount { get; set; }
    public DateTime? PaidAt { get; set; }
}
public class Review
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;
    public int? OrderId { get; set; }
    public Order? Order { get; set; }
    [Range(1,5)] public int Rating { get; set; }
    [MaxLength(120)] public string? Title { get; set; }
    [Required, MaxLength(1000)] public string Comment { get; set; } = string.Empty;
    public bool IsApproved { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
