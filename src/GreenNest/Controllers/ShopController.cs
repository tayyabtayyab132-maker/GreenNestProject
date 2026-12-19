using GreenNest.Data;
using GreenNest.Services;
using GreenNest.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace GreenNest.Controllers;
public class ShopController : Controller
{
    private readonly ICatalogService _catalog; private readonly ApplicationDbContext _db; private readonly IReviewService _reviews;
    public ShopController(ICatalogService catalog, ApplicationDbContext db, IReviewService reviews)
    { _catalog=catalog; _db=db; _reviews=reviews; }
    public async Task<IActionResult> Index(string? search,int? categoryId,string? sort,string? sunlight,
        string? difficulty,string? suitability,int page=1)
    {
        var vm = new ShopViewModel { Search=search, CategoryId=categoryId, Sort=sort, Sunlight=sunlight,
            Difficulty=difficulty, Suitability=suitability,
            Categories=await _db.Categories.Where(c=>c.IsActive).OrderBy(c=>c.SortOrder).ToListAsync(),
            Result=await _catalog.SearchAsync(new ShopQuery(search,categoryId,sort,sunlight,difficulty,suitability,page)) };
        return View(vm);
    }
    public async Task<IActionResult> Details(string slug)
    {
        var product = await _catalog.GetBySlugAsync(slug);
        if (product == null) return NotFound();
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var canReview = userId != null && await _reviews.HasPurchasedAsync(userId, product.Id)
            && !await _db.Reviews.AnyAsync(r=>r.UserId==userId && r.ProductId==product.Id);
        var related = await _db.Products.Include(p=>p.Category).Include(p=>p.Reviews)
            .Where(p=>p.IsActive && p.CategoryId==product.CategoryId && p.Id!=product.Id).Take(4).ToListAsync();
        return View(new ProductDetailsViewModel{Product=product,Related=related,CanReview=canReview});
    }
    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Review(ReviewViewModel vm)
    {
        if (!ModelState.IsValid) { TempData["Error"]="Please complete the review form correctly."; return RedirectToAction(nameof(Details),new{slug=vm.Slug}); }
        try
        {
            await _reviews.AddAsync(User.FindFirstValue(ClaimTypes.NameIdentifier)!, vm.ProductId, vm.Rating, vm.Title, vm.Comment);
            TempData["Success"]="Thank you. Your review was submitted for moderation.";
        }
        catch (InvalidOperationException ex) { TempData["Error"]=ex.Message; }
        return RedirectToAction(nameof(Details),new{slug=vm.Slug});
    }
}
