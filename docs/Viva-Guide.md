# GreenNest Viva Guide (Roman Urdu + English)
- MVC kya hai? Model = data/entities, View = Razor pages, Controller = request handle
  karke service ko call karta hai. Business logic Services mein hai, views mein nahi.
- EF Core Code-First: pehle C# classes (Models), phir migration se SQL tables bante
  hain. `Data/Migrations/InitialCreate` dikhayen. DbContext database ka gateway hai.
- Identity: password hash hota hai, plain text kabhi save nahi. Roles Admin/Customer;
  Admin Area par `[Authorize(Roles="Admin")]` hai, customer wahan nahi ja sakta.
- Cart/Order: price aur total hamesha server par database se calculate hote hain,
  browser ki bheji hui price par bharosa nahi. Order par stock transaction mein kam
  hota hai; cancel par wapas. OrderItem mein naam/price snapshot hai taake product
  delete/price change se purana order na badle.
- Plant Care feature: Product par Sunlight, WateringFrequency, Difficulty, Suitability
  fields hain; Plant Care page inhi par filter karta hai — database-driven hai.
- Docker: Dockerfile app ki image banata hai; docker-compose app (8081) + SQL Server
  (14334) containers, volumes aur healthcheck ke saath chalata hai. Ports pehle
  project se alag hain taake dono saath chal saken.
- CI/CD: GitHub push par Actions restore -> build -> test -> docker build karta hai,
  main par image GHCR par publish hoti hai. Azure nahi hai, fake deploy bhi nahi.
- Demo change locations: rang `wwwroot/css/design-system.css`, delivery fee
  `Services/StoreLogic.cs`, seed products `Data/SeedData.cs`, homepage
  `Views/Home/Index.cshtml`.
Apne alfaaz mein samjha kar demo dein aur chhoti tabdeeli karke apna commit zaroor karein.
