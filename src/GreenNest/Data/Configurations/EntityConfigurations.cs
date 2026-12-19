using GreenNest.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GreenNest.Data.Configurations;

public class ProfileConfig : IEntityTypeConfiguration<CustomerProfile>
{ public void Configure(EntityTypeBuilder<CustomerProfile> e){ e.HasIndex(x=>x.UserId).IsUnique();
  e.HasOne(x=>x.User).WithOne(x=>x.Profile).HasForeignKey<CustomerProfile>(x=>x.UserId).OnDelete(DeleteBehavior.Cascade);} }
public class AddressConfig : IEntityTypeConfiguration<Address>
{ public void Configure(EntityTypeBuilder<Address> e){ e.HasIndex(x=>x.UserId);
  e.HasOne(x=>x.User).WithMany(x=>x.Addresses).HasForeignKey(x=>x.UserId).OnDelete(DeleteBehavior.Cascade);} }
public class CategoryConfig : IEntityTypeConfiguration<Category>
{ public void Configure(EntityTypeBuilder<Category> e){ e.HasIndex(x=>x.Slug).IsUnique(); e.HasIndex(x=>x.Name);} }
public class ProductConfig : IEntityTypeConfiguration<Product>
{ public void Configure(EntityTypeBuilder<Product> e){
  e.Property(x=>x.Price).HasPrecision(18,2); e.Property(x=>x.CompareAtPrice).HasPrecision(18,2);
  e.HasIndex(x=>x.Slug).IsUnique(); e.HasIndex(x=>x.Name); e.HasIndex(x=>x.CategoryId);
  e.HasIndex(x=>x.Sunlight); e.HasIndex(x=>x.Difficulty); e.HasIndex(x=>x.Suitability);
  e.ToTable(t=>t.HasCheckConstraint("CK_Product_Price","Price >= 0"));
  e.ToTable(t=>t.HasCheckConstraint("CK_Product_Stock","StockQuantity >= 0"));
  e.HasOne(x=>x.Category).WithMany(x=>x.Products).HasForeignKey(x=>x.CategoryId).OnDelete(DeleteBehavior.Restrict);} }
public class CartConfig : IEntityTypeConfiguration<ShoppingCart>
{ public void Configure(EntityTypeBuilder<ShoppingCart> e){ e.HasIndex(x=>x.UserId).IsUnique();
  e.HasOne(x=>x.User).WithOne(x=>x.Cart).HasForeignKey<ShoppingCart>(x=>x.UserId).OnDelete(DeleteBehavior.Cascade);} }
public class CartItemConfig : IEntityTypeConfiguration<CartItem>
{ public void Configure(EntityTypeBuilder<CartItem> e){ e.HasIndex(x=>new{x.ShoppingCartId,x.ProductId}).IsUnique();
  e.ToTable(t=>t.HasCheckConstraint("CK_CartItem_Qty","Quantity > 0"));
  e.HasOne(x=>x.ShoppingCart).WithMany(x=>x.Items).HasForeignKey(x=>x.ShoppingCartId).OnDelete(DeleteBehavior.Cascade);
  e.HasOne(x=>x.Product).WithMany(x=>x.CartItems).HasForeignKey(x=>x.ProductId).OnDelete(DeleteBehavior.Cascade);} }
public class OrderConfig : IEntityTypeConfiguration<Order>
{ public void Configure(EntityTypeBuilder<Order> e){
  e.Property(x=>x.Subtotal).HasPrecision(18,2); e.Property(x=>x.DeliveryFee).HasPrecision(18,2); e.Property(x=>x.Total).HasPrecision(18,2);
  e.HasIndex(x=>x.OrderNumber).IsUnique(); e.HasIndex(x=>x.UserId); e.HasIndex(x=>x.Status);
  e.HasOne(x=>x.User).WithMany(x=>x.Orders).HasForeignKey(x=>x.UserId).OnDelete(DeleteBehavior.Restrict);} }
public class OrderItemConfig : IEntityTypeConfiguration<OrderItem>
{ public void Configure(EntityTypeBuilder<OrderItem> e){ e.Property(x=>x.UnitPrice).HasPrecision(18,2);
  e.HasOne(x=>x.Order).WithMany(x=>x.Items).HasForeignKey(x=>x.OrderId).OnDelete(DeleteBehavior.Cascade);
  // Product delete must not destroy order history: snapshot name/price remain.
  e.HasOne(x=>x.Product).WithMany(x=>x.OrderItems).HasForeignKey(x=>x.ProductId).OnDelete(DeleteBehavior.SetNull);} }
public class PaymentConfig : IEntityTypeConfiguration<Payment>
{ public void Configure(EntityTypeBuilder<Payment> e){ e.Property(x=>x.Amount).HasPrecision(18,2); e.HasIndex(x=>x.OrderId).IsUnique();
  e.HasOne(x=>x.Order).WithOne(x=>x.Payment).HasForeignKey<Payment>(x=>x.OrderId).OnDelete(DeleteBehavior.Cascade);} }
public class ReviewConfig : IEntityTypeConfiguration<Review>
{ public void Configure(EntityTypeBuilder<Review> e){ e.HasIndex(x=>new{x.UserId,x.ProductId}).IsUnique(); e.HasIndex(x=>x.ProductId);
  e.ToTable(t=>t.HasCheckConstraint("CK_Review_Rating","Rating BETWEEN 1 AND 5"));
  e.HasOne(x=>x.Product).WithMany(x=>x.Reviews).HasForeignKey(x=>x.ProductId).OnDelete(DeleteBehavior.Cascade);
  e.HasOne(x=>x.User).WithMany(x=>x.Reviews).HasForeignKey(x=>x.UserId).OnDelete(DeleteBehavior.Restrict);
  e.HasOne(x=>x.Order).WithMany().HasForeignKey(x=>x.OrderId).OnDelete(DeleteBehavior.SetNull);} }
