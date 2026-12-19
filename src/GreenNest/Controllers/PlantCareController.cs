using GreenNest.Data;
using GreenNest.Services;
using GreenNest.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GreenNest.Controllers;
public class PlantCareController : Controller
{
    private readonly ICatalogService _catalog; private readonly ApplicationDbContext _db;
    public PlantCareController(ICatalogService catalog, ApplicationDbContext db){_catalog=catalog;_db=db;}
    public async Task<IActionResult> Index(string? sunlight,string? difficulty,string? suitability,int page=1)
    {
        var vm = new ShopViewModel { Sunlight=sunlight, Difficulty=difficulty, Suitability=suitability,
            Categories=await _db.Categories.Where(c=>c.IsActive).OrderBy(c=>c.SortOrder).ToListAsync(),
            Result=await _catalog.SearchAsync(new ShopQuery(null,null,null,sunlight,difficulty,suitability,page,12)) };
        // Plant Care discovery focuses on products that actually carry care attributes.
        vm.Result = vm.Result with { Items = vm.Result.Items.Where(p=>p.Sunlight!=null).ToList() };
        return View(vm);
    }
}
