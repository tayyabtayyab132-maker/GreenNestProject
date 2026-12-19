using GreenNest.Models;
using GreenNest.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GreenNest.Data;

/// Clearly-identified demo seed data. Demo logins are documented in README; change passwords before real use.
public static class SeedData
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<ApplicationDbContext>();
        await db.Database.MigrateAsync();
        var roles = services.GetRequiredService<RoleManager<IdentityRole>>();
        var users = services.GetRequiredService<UserManager<ApplicationUser>>();
        foreach (var role in new[] { "Admin", "Customer" })
            if (!await roles.RoleExistsAsync(role)) await roles.CreateAsync(new IdentityRole(role));
        var admin = await EnsureUser(users, "admin@greennest.local", "Admin@123", "GreenNest Admin", "Admin");
        var demo = await EnsureUser(users, "customer@demo.local", "Customer@123", "Demo Customer", "Customer");
        if (await db.Categories.AnyAsync()) return;

        var cats = new[]
        {
            ("Indoor Plants","Leafy companions for living rooms, desks and calm corners."),
            ("Outdoor Plants","Hardy plants for balconies, patios and gardens."),
            ("Succulents","Low-water sculptural plants for bright shelves."),
            ("Flowering Plants","Colour and fragrance for pots and borders."),
            ("Planters and Pots","Ceramic, terracotta and woven homes for your plants."),
            ("Gardening Tools","Reliable everyday tools for pruning and potting."),
            ("Plant Care Products","Soil, feed and gentle protection for healthy growth.")
        }.Select((c,i) => new Category { Name=c.Item1, Slug=StoreLogic.Slugify(c.Item1), Description=c.Item2, SortOrder=i+1,
            ImageUrl=$"/images/categories/{StoreLogic.Slugify(c.Item1)}.svg" }).ToList();
        db.Categories.AddRange(cats); await db.SaveChangesAsync();
        Category C(string n) => cats.First(c => c.Name == n);
        Product P(string name,string cat,decimal price,int stock,string desc,string? type=null,string? sun=null,
            string? water=null,string? diff=null,string? suit=null,string? care=null,bool best=false,bool feat=false,decimal? compare=null) => new()
        { Name=name, Slug=StoreLogic.Slugify(name), CategoryId=C(cat).Id, Price=price, CompareAtPrice=compare, StockQuantity=stock,
          Description=desc, PlantType=type, Sunlight=sun, WateringFrequency=water, Difficulty=diff, Suitability=suit,
          CareInstructions=care, IsBestSeller=best, IsFeatured=feat, ImageUrl=$"/images/products/{StoreLogic.Slugify(name)}.svg" };
        var products = new List<Product>
        {
            P("Monstera Deliciosa","Indoor Plants",3499,18,"Iconic split leaves that turn any corner into a calm botanical statement.","Tropical foliage","Bright Indirect","Weekly","Beginner","Indoor","Water when the top 5 cm of soil is dry. Wipe leaves monthly.",true,true,3999),
            P("Snake Plant","Indoor Plants",1899,30,"Architectural upright leaves and famously forgiving care for busy homes.","Succulent foliage","Low Light","Every 2-3 weeks","Beginner","Indoor","Avoid overwatering; let soil dry fully between drinks.",true,true),
            P("Fiddle Leaf Fig","Indoor Plants",5499,8,"A sculptural statement tree with broad violin-shaped leaves.","Statement tree","Bright Indirect","Weekly","Intermediate","Indoor","Keep in one bright spot and rotate weekly for even growth.",false,true),
            P("Peace Lily","Indoor Plants",2299,22,"Glossy leaves and elegant white blooms; tells you when it is thirsty.","Flowering foliage","Low Light","Weekly","Beginner","Indoor","Keep soil lightly moist and mist leaves in dry weather.",true,false),
            P("Bougainvillea","Outdoor Plants",1599,20,"Vivid papery bracts for sunny balconies and garden walls.","Climbing shrub","Full Sun","Twice a week","Beginner","Outdoor","Prune after flowering and feed in spring.",false,true),
            P("Jasmine Plant","Flowering Plants",1299,26,"Fragrant white star flowers for evening balconies.","Fragrant climber","Full Sun","Daily in summer","Beginner","Outdoor","Water daily in heat; pinch tips to encourage bushiness.",true,false),
            P("Rose Bush","Flowering Plants",1799,15,"Classic garden roses with repeat blooms through the season.","Flowering shrub","Full Sun","Daily in summer","Intermediate","Outdoor","Feed fortnightly and deadhead spent blooms."),
            P("Echeveria Rosette","Succulents",899,40,"A perfect pastel rosette for desks and sunny windowsills.","Succulent","Bright Indirect","Every 2-3 weeks","Beginner","Indoor","Water at the base only; never let water sit in the rosette.",true,true),
            P("Jade Plant","Succulents",1199,28,"Glossy coin leaves on a miniature tree-like trunk.","Succulent","Bright Indirect","Every 2 weeks","Beginner","Both","Bright light keeps growth compact; water sparingly in winter.",false,true),
            P("Aloe Vera","Succulents",999,32,"A practical classic with soothing gel-filled leaves.","Medicinal succulent","Bright Indirect","Every 2 weeks","Beginner","Both","Use gritty, fast-draining soil and a pot with drainage."),
            P("Terracotta Planter Set","Planters and Pots",1499,25,"Three breathable terracotta pots with drainage trays."),
            P("Ceramic Sage Pot","Planters and Pots",1999,16,"Hand-finished sage ceramic planter with drainage hole.",null,null,null,null,null,null,false,true),
            P("Precision Pruning Shears","Gardening Tools",1299,35,"Clean cuts for stems, herbs and light branches."),
            P("Garden Tool Set","Gardening Tools",2499,14,"Trowel, transplanter, cultivator and fork with ash-wood handles.",null,null,null,null,null,null,true,false),
            P("Organic Potting Mix","Plant Care Products",799,60,"Airy peat-free mix with perlite and compost for indoor plants."),
            P("Neem Oil Spray","Plant Care Products",649,45,"Gentle plant-care spray for leaves and common pests.")
        };
        db.Products.AddRange(products); await db.SaveChangesAsync();

        var address = new Address { UserId=demo.Id, FullName="Demo Customer", Phone="0300-0000000",
            Line1="12 Garden Lane", City="Lahore", PostalCode="54000", IsDefault=true };
        db.Addresses.Add(address);
        db.CustomerProfiles.Add(new CustomerProfile { UserId=demo.Id, FullName="Demo Customer", Phone="0300-0000000" });
        // Sample delivered order so demo reviews are genuinely purchase-linked.
        var monstera = products[0]; var snake = products[1];
        var subtotal = monstera.Price + snake.Price;
        var order = new Order { OrderNumber="GN-DEMO-0001", UserId=demo.Id, RecipientName=address.FullName,
            Phone=address.Phone, AddressLine=address.Line1, City=address.City, PostalCode=address.PostalCode,
            Status=OrderStatus.Delivered, Subtotal=subtotal, DeliveryFee=StoreLogic.DeliveryFee(subtotal),
            Total=subtotal+StoreLogic.DeliveryFee(subtotal), PlacedAt=DateTime.UtcNow.AddDays(-9),
            Items=new List<OrderItem>{
                new(){ProductId=monstera.Id,ProductName=monstera.Name,UnitPrice=monstera.Price,Quantity=1},
                new(){ProductId=snake.Id,ProductName=snake.Name,UnitPrice=snake.Price,Quantity=1}},
            Payment=new Payment{Method="Cash on Delivery",Status=PaymentStatus.Paid,
                Amount=subtotal+StoreLogic.DeliveryFee(subtotal),PaidAt=DateTime.UtcNow.AddDays(-7)} };
        db.Orders.Add(order); await db.SaveChangesAsync();
        db.Reviews.AddRange(
            new Review{ProductId=monstera.Id,UserId=demo.Id,OrderId=order.Id,Rating=5,Title="Sample review",
                Comment="Sample demo review: arrived healthy with a new leaf already unfurling.",IsApproved=true},
            new Review{ProductId=snake.Id,UserId=demo.Id,OrderId=order.Id,Rating=5,Title="Sample review",
                Comment="Sample demo review: perfect for a low-light corner and very low maintenance.",IsApproved=true});
        await db.SaveChangesAsync();
        _ = admin;
    }
    private static async Task<ApplicationUser> EnsureUser(UserManager<ApplicationUser> users,
        string email,string password,string name,string role)
    {
        var user = await users.FindByEmailAsync(email);
        if (user == null)
        {
            user = new ApplicationUser { UserName=email, Email=email, FullName=name, EmailConfirmed=true };
            var result = await users.CreateAsync(user, password);
            if (!result.Succeeded) throw new InvalidOperationException(string.Join("; ", result.Errors.Select(e=>e.Description)));
        }
        if (!await users.IsInRoleAsync(user, role)) await users.AddToRoleAsync(user, role);
        return user;
    }
}
