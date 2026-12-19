# GreenNest — Project Specification
Premium plant & gardening e-commerce. Tagline: Grow Something Beautiful.
Customers: home decorators, beginner plant owners, gardening enthusiasts, gift buyers.
Stack: ASP.NET Core MVC 10, SQL Server, EF Core Code-First, Identity, Bootstrap 5,
Docker/Compose, GitHub Actions, xUnit. No Azure, React, Node backend or microservices.
Modules 1-12 and the Plant Care signature feature are implemented as listed in README.
Business rules: prices/totals/stock always recalculated server-side; Cash on Delivery
only, no card data; free delivery at Rs. 5,000+, otherwise Rs. 350; reviews only for
purchased products, one per customer/product, admin-moderated; stock reduced in the
order transaction and restored on eligible cancellation; order items snapshot name+price.
Seed/demo data is clearly identified (demo accounts, sample order/reviews/testimonials).
