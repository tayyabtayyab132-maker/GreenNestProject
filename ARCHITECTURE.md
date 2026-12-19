# GreenNest Architecture
Layers: Controllers (thin) -> Services (Cart, Order, Catalog, Review business logic)
-> EF Core DbContext (SQL Server). ViewModels for forms/display. Admin functionality
in an Admin Area with its own layout/sidebar. Identity for auth/roles; anti-forgery on
all POSTs; uploads validated (extension, 3 MB, generated safe filenames).
Startup applies EF migrations then seeds demo data (controlled, logged on failure);
Docker Compose healthchecks wait for SQL Server readiness first.

## ER Diagram
```mermaid
erDiagram
    ApplicationUser ||--o| CustomerProfile : has
    ApplicationUser ||--o{ Address : owns
    ApplicationUser ||--o| ShoppingCart : has
    ApplicationUser ||--o{ Order : places
    ApplicationUser ||--o{ Review : writes
    Category ||--o{ Product : contains
    ShoppingCart ||--o{ CartItem : contains
    Product ||--o{ CartItem : "added as"
    Order ||--o{ OrderItem : contains
    Product ||--o{ OrderItem : "snapshot in"
    Order ||--|| Payment : "paid by"
    Product ||--o{ Review : receives
    Order ||--o{ Review : "purchase proof"
```
Key decisions: decimal money (18,2); unique indexes on slugs, order number,
cart-per-user, cart item product, review per user+product; check constraints for
non-negative price/stock, positive quantity, rating 1-5; OrderItem.ProductId uses
SetNull so deleting a product never destroys order history (name/price snapshots);
Category delete is Restrict while products exist; indexes on name/category and the
plant-care filter columns (sunlight, difficulty, suitability).
