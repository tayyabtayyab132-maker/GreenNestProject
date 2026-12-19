using System.ComponentModel.DataAnnotations;
using GreenNest.Models;
using GreenNest.Services;

namespace GreenNest.ViewModels;

public class HomeViewModel
{
    public List<Category> Categories { get; set; } = new();
    public List<Product> BestSellers { get; set; } = new();
    public List<Product> Indoor { get; set; } = new();
    public List<Product> BeginnerFriendly { get; set; } = new();
}
public class ShopViewModel
{
    public PagedProducts Result { get; set; } = new(new(), 0, 1, 9);
    public List<Category> Categories { get; set; } = new();
    public string? Search { get; set; } public int? CategoryId { get; set; } public string? Sort { get; set; }
    public string? Sunlight { get; set; } public string? Difficulty { get; set; } public string? Suitability { get; set; }
}
public class ProductDetailsViewModel
{
    public Product Product { get; set; } = null!;
    public List<Product> Related { get; set; } = new();
    public bool CanReview { get; set; }
    public double AverageRating => Product.Reviews.Count == 0 ? 0 : Product.Reviews.Average(r => r.Rating);
}
public class CartViewModel
{
    public ShoppingCart Cart { get; set; } = null!;
    public decimal Subtotal { get; set; } public decimal DeliveryFee { get; set; } public decimal Total => Subtotal + DeliveryFee;
}
public class CheckoutViewModel
{
    public CartViewModel Cart { get; set; } = null!;
    public List<Address> Addresses { get; set; } = new();
    public int? SelectedAddressId { get; set; }
    [MaxLength(100)] public string? FullName { get; set; }
    [MaxLength(30)] public string? Phone { get; set; }
    [MaxLength(200)] public string? Line1 { get; set; }
    [MaxLength(80)] public string? City { get; set; }
    [MaxLength(20)] public string? PostalCode { get; set; }
    public bool SaveAddress { get; set; }
}
public class RegisterViewModel
{
    [Required, MaxLength(100)] public string FullName { get; set; } = string.Empty;
    [Required, EmailAddress] public string Email { get; set; } = string.Empty;
    [Required, DataType(DataType.Password), StringLength(100, MinimumLength = 8)] public string Password { get; set; } = string.Empty;
    [DataType(DataType.Password), Compare(nameof(Password), ErrorMessage = "Passwords do not match.")] public string ConfirmPassword { get; set; } = string.Empty;
}
public class LoginViewModel
{
    [Required, EmailAddress] public string Email { get; set; } = string.Empty;
    [Required, DataType(DataType.Password)] public string Password { get; set; } = string.Empty;
    public bool RememberMe { get; set; }
}
public class ProfileViewModel
{
    [Required, MaxLength(100)] public string FullName { get; set; } = string.Empty;
    [EmailAddress] public string Email { get; set; } = string.Empty;
    [MaxLength(30)] public string? Phone { get; set; }
    public List<Address> Addresses { get; set; } = new();
}
public class AddressViewModel
{
    public int Id { get; set; }
    [Required, MaxLength(100)] public string FullName { get; set; } = string.Empty;
    [Required, MaxLength(30)] public string Phone { get; set; } = string.Empty;
    [Required, MaxLength(200)] public string Line1 { get; set; } = string.Empty;
    [Required, MaxLength(80)] public string City { get; set; } = string.Empty;
    [MaxLength(20)] public string? PostalCode { get; set; }
    public bool IsDefault { get; set; }
}
public class ChangePasswordViewModel
{
    [Required, DataType(DataType.Password)] public string CurrentPassword { get; set; } = string.Empty;
    [Required, DataType(DataType.Password), StringLength(100, MinimumLength = 8)] public string NewPassword { get; set; } = string.Empty;
    [DataType(DataType.Password), Compare(nameof(NewPassword))] public string ConfirmPassword { get; set; } = string.Empty;
}
public class ReviewViewModel
{
    public int ProductId { get; set; } public string Slug { get; set; } = string.Empty;
    [Range(1,5)] public int Rating { get; set; } = 5;
    [MaxLength(120)] public string? Title { get; set; }
    [Required, MaxLength(1000)] public string Comment { get; set; } = string.Empty;
}
public class DashboardViewModel
{
    public int Customers { get; set; } public int Products { get; set; } public int Orders { get; set; }
    public decimal Sales { get; set; } public int PendingOrders { get; set; }
    public List<Product> LowStock { get; set; } = new();
    public List<Order> RecentOrders { get; set; } = new();
    public Dictionary<string,int> OrdersByStatus { get; set; } = new();
}
public class ProductFormViewModel
{
    public int Id { get; set; }
    [Required] public int CategoryId { get; set; }
    [Required, MaxLength(140)] public string Name { get; set; } = string.Empty;
    [Required, MaxLength(2000)] public string Description { get; set; } = string.Empty;
    [Range(0, 1000000)] public decimal Price { get; set; }
    [Range(0, 1000000)] public decimal? CompareAtPrice { get; set; }
    [Range(0, 100000)] public int StockQuantity { get; set; }
    public string? ImageUrl { get; set; }
    public IFormFile? Image { get; set; }
    public bool IsActive { get; set; } = true; public bool IsFeatured { get; set; } public bool IsBestSeller { get; set; }
    [MaxLength(60)] public string? PlantType { get; set; }
    [MaxLength(60)] public string? Sunlight { get; set; }
    [MaxLength(60)] public string? WateringFrequency { get; set; }
    [MaxLength(30)] public string? Difficulty { get; set; }
    [MaxLength(30)] public string? Suitability { get; set; }
    [MaxLength(1000)] public string? CareInstructions { get; set; }
    public List<Category> Categories { get; set; } = new();
}
public class CategoryFormViewModel
{
    public int Id { get; set; }
    [Required, MaxLength(80)] public string Name { get; set; } = string.Empty;
    [MaxLength(300)] public string? Description { get; set; }
    public bool IsActive { get; set; } = true; public int SortOrder { get; set; }
}
public class ReportViewModel
{
    public decimal TotalSales { get; set; } public int TotalOrders { get; set; } public decimal AverageOrderValue { get; set; }
    public List<(string Product, int Quantity, decimal Revenue)> ProductWise { get; set; } = new();
    public Dictionary<string,int> ByStatus { get; set; } = new();
}
