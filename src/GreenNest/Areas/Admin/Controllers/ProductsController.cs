using GreenNest.Data;
using GreenNest.Models;
using GreenNest.Services;
using GreenNest.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GreenNest.Areas.Admin.Controllers;
[Area("Admin"), Authorize(Roles="Admin")]
public class ProductsController : Controller
{
    private readonly ApplicationDbContext _db; private readonly IWebHostEnvironment _env;
    public ProductsController(ApplicationDbContext db,IWebHostEnvironment env){_db=db;_env=env;}
    public async Task<IActionResult> Index(string? search)
    {
        var q=_db.Products.Include(p=>p.Category).AsQueryable();
        if(!string.IsNullOrWhiteSpace(search))q=q.Where(p=>p.Name.Contains(search));
        ViewData["Search"]=search;
        return View(await q.OrderBy(p=>p.Name).ToListAsync());
    }
    public async Task<IActionResult> Create() => View("Form",await Form(new ProductFormViewModel()));
    public async Task<IActionResult> Edit(int id)
    {
        var p=await _db.Products.FindAsync(id); if(p==null)return NotFound();
        return View("Form",await Form(new ProductFormViewModel{Id=p.Id,CategoryId=p.CategoryId,Name=p.Name,
            Description=p.Description,Price=p.Price,CompareAtPrice=p.CompareAtPrice,StockQuantity=p.StockQuantity,
            ImageUrl=p.ImageUrl,IsActive=p.IsActive,IsFeatured=p.IsFeatured,IsBestSeller=p.IsBestSeller,
            PlantType=p.PlantType,Sunlight=p.Sunlight,WateringFrequency=p.WateringFrequency,Difficulty=p.Difficulty,
            Suitability=p.Suitability,CareInstructions=p.CareInstructions}));
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(ProductFormViewModel vm)
    {
        if(vm.CompareAtPrice.HasValue && vm.CompareAtPrice<vm.Price)
            ModelState.AddModelError(nameof(vm.CompareAtPrice),"Compare-at price should not be lower than price.");
        string? uploaded=null;
        if(vm.Image is {Length:>0})
        {
            var ext=Path.GetExtension(vm.Image.FileName).ToLowerInvariant();
            if(!new[]{".jpg",".jpeg",".png",".webp",".svg"}.Contains(ext)) ModelState.AddModelError(nameof(vm.Image),"Only JPG, PNG, WebP or SVG images are allowed.");
            else if(vm.Image.Length>3*1024*1024) ModelState.AddModelError(nameof(vm.Image),"Image must be 3 MB or smaller.");
            else
            {
                var folder=Path.Combine(_env.WebRootPath,"uploads","products"); Directory.CreateDirectory(folder);
                var file=$"{Guid.NewGuid():N}{ext}"; // safe generated name, never trust client filename
                await using var stream=System.IO.File.Create(Path.Combine(folder,file));
                await vm.Image.CopyToAsync(stream);
                uploaded=$"/uploads/products/{file}";
            }
        }
        if(!ModelState.IsValid)return View("Form",await Form(vm));
        Product p;
        if(vm.Id==0){p=new Product();_db.Products.Add(p);}
        else{p=await _db.Products.FindAsync(vm.Id)??throw new InvalidOperationException("Product not found.");}
        p.CategoryId=vm.CategoryId;p.Name=vm.Name;p.Description=vm.Description;p.Price=vm.Price;
        p.CompareAtPrice=vm.CompareAtPrice;p.StockQuantity=vm.StockQuantity;p.IsActive=vm.IsActive;
        p.IsFeatured=vm.IsFeatured;p.IsBestSeller=vm.IsBestSeller;p.PlantType=vm.PlantType;p.Sunlight=vm.Sunlight;
        p.WateringFrequency=vm.WateringFrequency;p.Difficulty=vm.Difficulty;p.Suitability=vm.Suitability;
        p.CareInstructions=vm.CareInstructions;
        if(uploaded!=null)p.ImageUrl=uploaded;
        var baseSlug=StoreLogic.Slugify(vm.Name); var slug=baseSlug; var n=2;
        while(await _db.Products.AnyAsync(x=>x.Slug==slug&&x.Id!=p.Id)) slug=$"{baseSlug}-{n++}";
        p.Slug=slug;
        await _db.SaveChangesAsync();TempData["Success"]="Product saved.";
        return RedirectToAction(nameof(Index));
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var p=await _db.Products.FindAsync(id);
        if(p!=null){_db.Products.Remove(p);await _db.SaveChangesAsync();TempData["Success"]="Product deleted. Order history snapshots are preserved.";}
        return RedirectToAction(nameof(Index));
    }
    private async Task<ProductFormViewModel> Form(ProductFormViewModel vm)
    { vm.Categories=await _db.Categories.OrderBy(c=>c.SortOrder).ToListAsync(); return vm; }
}
