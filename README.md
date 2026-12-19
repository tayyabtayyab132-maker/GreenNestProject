# GreenNest — Premium Plant & Gardening E-Commerce Platform

**Tagline:** Grow Something Beautiful.

GreenNest is a complete ASP.NET Core MVC 10 e-commerce application for indoor plants,
outdoor plants, succulents, planters, gardening tools and plant-care essentials. Its
signature feature is database-driven **Plant Care** discovery: every plant carries
sunlight, watering frequency, difficulty, indoor/outdoor suitability and care
instructions, and customers can filter plants by those attributes.

## Technology Stack
- Frontend: HTML5, CSS3, JavaScript, Bootstrap 5, Razor Views
- Backend: C#, ASP.NET Core MVC 10 (.NET 10)
- Database: Microsoft SQL Server, EF Core 10 Code-First + migrations
- Authentication: ASP.NET Core Identity, Admin + Customer roles
- Containerization: Docker + Docker Compose
- CI/CD: GitHub Actions (build, test, Docker image, publish to GHCR). **No Azure.**
- Tests: xUnit

## Main Features (12 modules)
Registration/login/logout with hashed passwords and roles; profile, addresses and
password change; product CRUD with validated image upload; category CRUD; shop with
search, category/care filters, price sorting and pagination; product details with
plant-care data and reviews; cart with stock validation; checkout with Cash on
Delivery; orders with unique numbers, history, status tracking and admin status
management; admin dashboard (customers/products/orders/sales/pending/low stock);
inventory reduction on order and restoration on cancellation; purchase-only reviews
with admin moderation; sales, product-wise and order-status reports.

## Prerequisites (all free)
- Visual Studio Community 2026 with "ASP.NET and web development" workload, **or** .NET 10 SDK
- SQL Server LocalDB (ships with Visual Studio) or SQL Server Express
- Docker Desktop (only for the Docker route)
- Git + a GitHub account (only for GitHub/CI-CD)

## Run in Visual Studio (easiest)
1. Extract the ZIP.
2. Open `GreenNest.sln` in Visual Studio Community 2026.
3. Press **F5**. NuGet packages restore on first run (internet needed once).
4. The database `GreenNestDb` is created on LocalDB automatically (migrations +
   demo seed run at startup). Browser opens at `http://localhost:5291`.

If LocalDB is unavailable, install SQL Server Express and change
`ConnectionStrings:DefaultConnection` in `src/GreenNest/appsettings.json` to e.g.
`Server=.\SQLEXPRESS;Database=GreenNestDb;Trusted_Connection=True;TrustServerCertificate=True`.

## Demo Logins (seed data — change passwords before any real use)
- Admin: `admin@greennest.local` / `Admin@123`
- Customer: `customer@demo.local` / `Customer@123` (has a sample delivered order + reviews)

## Database / Migrations
```powershell
dotnet tool install -g dotnet-ef
dotnet ef migrations add <Name> --project src/GreenNest --startup-project src/GreenNest --output-dir Data/Migrations
dotnet ef database update --project src/GreenNest --startup-project src/GreenNest
```
The app also applies migrations automatically at startup (controlled process,
documented in ARCHITECTURE.md).

## Run with Docker
Ports are **8081** (web) and **14334** (SQL) so GreenNest can run beside the
Aftab Fashion Store project (8080/14333).
```powershell
docker compose up --build
# open http://localhost:8081
docker compose down        # stop (data volumes are kept)
docker compose down -v     # stop and delete database/uploads volumes
```
SQL credentials come from `MSSQL_SA_PASSWORD` (see `.env.example`); the compose
default is a clearly-marked local-dev value only.

## GitHub + CI/CD
1. Create an empty GitHub repository (no README) named e.g. `GreenNest`.
2. In the project folder:
   ```powershell
   git init
   git add .
   git commit -m "Initial GreenNest project"
   git branch -M main
   git remote add origin https://github.com/<your-username>/GreenNest.git
   git push -u origin main
   ```
   Make further meaningful commits per feature as you customise the project.
3. Open the repository **Actions** tab: the `GreenNest CI/CD` workflow restores,
   builds, runs xUnit tests, builds the Docker image and, on `main`, publishes it
   to GitHub Container Registry (`ghcr.io/<owner>/greennest:latest`).
4. Demonstrate: green Actions run, test results in the log, the published package,
   and `docker compose ps` showing `greennest-web` + `greennest-db` running locally.
   Deployment to any Docker host is `docker compose pull && docker compose up -d`
   with the published image. Azure is intentionally excluded.

## Tests
```powershell
dotnet test GreenNest.sln -c Release
```

## Documentation
`PROJECT_SPEC.md`, `DESIGN_SYSTEM.md`, `ARCHITECTURE.md` (incl. ER diagram),
`IMPLEMENTATION_PLAN.md`, `docs/Testing-Report.md`, `docs/Viva-Guide.md`.

Roman Urdu summary: ZIP extract karo, Visual Studio mein `GreenNest.sln` kholo, F5
dabao — database aur demo data khud ban jayega. Docker ke liye project folder mein
`docker compose up --build` chalao aur browser mein `http://localhost:8081` kholo.
