using System.Diagnostics;
using GreenNest.Data;
using GreenNest.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GreenNest.Controllers;
public class HomeController : Controller
{
    private readonly ApplicationDbContext _db;
    public HomeController(ApplicationDbContext db) => _db = db;
    public async Task<IActionResult> Index()
    {
        var products = _db.Products.Include(p=>p.Category).Include(p=>p.Reviews).Where(p=>p.IsActive);
        var vm = new HomeViewModel
        {
            Categories = await _db.Categories.Where(c=>c.IsActive).OrderBy(c=>c.SortOrder).ToListAsync(),
            BestSellers = await products.Where(p=>p.IsBestSeller).Take(8).ToListAsync(),
            Indoor = await products.Where(p=>p.Suitability=="Indoor"||p.Suitability=="Both").Take(4).ToListAsync(),
            BeginnerFriendly = await products.Where(p=>p.Difficulty=="Beginner").Take(4).ToListAsync()
        };
        return View(vm);
    }
    public IActionResult About() => View();
    public IActionResult Privacy() => View();
    [ResponseCache(Duration=0,Location=ResponseCacheLocation.None,NoStore=true)]
    public IActionResult Error() => View(new { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
