using GreenNest.Data;
using GreenNest.Models;
using GreenNest.Services;
using GreenNest.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GreenNest.Areas.Admin.Controllers;
[Area("Admin"), Authorize(Roles="Admin")]
public class CategoriesController : Controller
{
    private readonly ApplicationDbContext _db;
    public CategoriesController(ApplicationDbContext db)=>_db=db;
    public async Task<IActionResult> Index() => View(await _db.Categories.Include(c=>c.Products)
        .OrderBy(c=>c.SortOrder).ToListAsync());
    public IActionResult Create() => View("Form",new CategoryFormViewModel());
    public async Task<IActionResult> Edit(int id)
    {
        var c=await _db.Categories.FindAsync(id); if(c==null)return NotFound();
        return View("Form",new CategoryFormViewModel{Id=c.Id,Name=c.Name,Description=c.Description,IsActive=c.IsActive,SortOrder=c.SortOrder});
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(CategoryFormViewModel vm)
    {
        if(!ModelState.IsValid)return View("Form",vm);
        Category c;
        if(vm.Id==0){c=new Category();_db.Categories.Add(c);}
        else{c=await _db.Categories.FindAsync(vm.Id)??throw new InvalidOperationException("Category not found.");}
        c.Name=vm.Name;c.Description=vm.Description;c.IsActive=vm.IsActive;c.SortOrder=vm.SortOrder;
        var baseSlug=StoreLogic.Slugify(vm.Name);var slug=baseSlug;var n=2;
        while(await _db.Categories.AnyAsync(x=>x.Slug==slug&&x.Id!=c.Id))slug=$"{baseSlug}-{n++}";
        c.Slug=slug;
        await _db.SaveChangesAsync();TempData["Success"]="Category saved.";
        return RedirectToAction(nameof(Index));
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var c=await _db.Categories.Include(x=>x.Products).FirstOrDefaultAsync(x=>x.Id==id);
        if(c==null)return RedirectToAction(nameof(Index));
        if(c.Products.Count>0){TempData["Error"]="Category has products. Move or delete them first.";return RedirectToAction(nameof(Index));}
        _db.Categories.Remove(c);await _db.SaveChangesAsync();TempData["Success"]="Category deleted.";
        return RedirectToAction(nameof(Index));
    }
}
