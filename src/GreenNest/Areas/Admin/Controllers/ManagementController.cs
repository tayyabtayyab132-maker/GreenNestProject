using GreenNest.Data;
using GreenNest.Models;
using GreenNest.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GreenNest.Areas.Admin.Controllers;
[Area("Admin"), Authorize(Roles="Admin")]
public class CustomersController : Controller
{
    private readonly UserManager<ApplicationUser> _users; private readonly ApplicationDbContext _db;
    public CustomersController(UserManager<ApplicationUser> users,ApplicationDbContext db){_users=users;_db=db;}
    public async Task<IActionResult> Index()
    {
        var customers=await _users.GetUsersInRoleAsync("Customer");
        ViewData["OrderCounts"]=await _db.Orders.GroupBy(o=>o.UserId).ToDictionaryAsync(g=>g.Key,g=>g.Count());
        return View(customers.OrderBy(c=>c.FullName).ToList());
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleLock(string id)
    {
        var user=await _users.FindByIdAsync(id);
        if(user!=null)
        {
            var locked=user.LockoutEnd.HasValue&&user.LockoutEnd>DateTimeOffset.UtcNow;
            await _users.SetLockoutEndDateAsync(user,locked?null:DateTimeOffset.UtcNow.AddYears(100));
            TempData["Success"]=locked?"Customer unlocked.":"Customer locked.";
        }
        return RedirectToAction(nameof(Index));
    }
}
[Area("Admin"), Authorize(Roles="Admin")]
public class InventoryController : Controller
{
    private readonly ApplicationDbContext _db;
    public InventoryController(ApplicationDbContext db)=>_db=db;
    public async Task<IActionResult> Index() => View(await _db.Products.Include(p=>p.Category)
        .OrderBy(p=>p.StockQuantity).ToListAsync());
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Adjust(int id,int stockQuantity)
    {
        if(stockQuantity<0){TempData["Error"]="Stock cannot be negative.";return RedirectToAction(nameof(Index));}
        var p=await _db.Products.FindAsync(id);
        if(p!=null){p.StockQuantity=stockQuantity;await _db.SaveChangesAsync();TempData["Success"]=$"{p.Name} stock updated.";}
        return RedirectToAction(nameof(Index));
    }
}
[Area("Admin"), Authorize(Roles="Admin")]
public class ReviewsController : Controller
{
    private readonly ApplicationDbContext _db;
    public ReviewsController(ApplicationDbContext db)=>_db=db;
    public async Task<IActionResult> Index() => View(await _db.Reviews.Include(r=>r.Product).Include(r=>r.User)
        .OrderBy(r=>r.IsApproved).ThenByDescending(r=>r.CreatedAt).ToListAsync());
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(int id)
    {var r=await _db.Reviews.FindAsync(id);if(r!=null){r.IsApproved=true;await _db.SaveChangesAsync();TempData["Success"]="Review approved.";}
     return RedirectToAction(nameof(Index));}
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {var r=await _db.Reviews.FindAsync(id);if(r!=null){_db.Reviews.Remove(r);await _db.SaveChangesAsync();TempData["Success"]="Review deleted.";}
     return RedirectToAction(nameof(Index));}
}
[Area("Admin"), Authorize(Roles="Admin")]
public class ReportsController : Controller
{
    private readonly ApplicationDbContext _db;
    public ReportsController(ApplicationDbContext db)=>_db=db;
    public async Task<IActionResult> Index()
    {
        var valid=_db.Orders.Where(o=>o.Status!=OrderStatus.Cancelled);
        var productWise=await _db.OrderItems.Where(i=>i.Order.Status!=OrderStatus.Cancelled)
            .GroupBy(i=>i.ProductName)
            .Select(g=>new{Product=g.Key,Quantity=g.Sum(i=>i.Quantity),Revenue=g.Sum(i=>i.UnitPrice*i.Quantity)})
            .OrderByDescending(x=>x.Revenue).ToListAsync();
        var vm=new ReportViewModel
        {
            TotalSales=await valid.SumAsync(o=>(decimal?)o.Total)??0,
            TotalOrders=await _db.Orders.CountAsync(),
            ProductWise=productWise.Select(x=>(x.Product,x.Quantity,x.Revenue)).ToList(),
            ByStatus=await _db.Orders.GroupBy(o=>o.Status).ToDictionaryAsync(g=>g.Key.ToString(),g=>g.Count())
        };
        var paidOrders=await valid.CountAsync();
        vm.AverageOrderValue=paidOrders==0?0:vm.TotalSales/paidOrders;
        return View(vm);
    }
}
