using GreenNest.Data;
using GreenNest.Models;
using GreenNest.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GreenNest.Areas.Admin.Controllers;
[Area("Admin"), Authorize(Roles="Admin")]
public class DashboardController : Controller
{
    private readonly ApplicationDbContext _db; private readonly UserManager<ApplicationUser> _users;
    public DashboardController(ApplicationDbContext db,UserManager<ApplicationUser> users){_db=db;_users=users;}
    public async Task<IActionResult> Index()
    {
        var customers = await _users.GetUsersInRoleAsync("Customer");
        var vm = new DashboardViewModel
        {
            Customers=customers.Count, Products=await _db.Products.CountAsync(), Orders=await _db.Orders.CountAsync(),
            Sales=await _db.Orders.Where(o=>o.Status!=OrderStatus.Cancelled).SumAsync(o=>(decimal?)o.Total)??0,
            PendingOrders=await _db.Orders.CountAsync(o=>o.Status==OrderStatus.Pending),
            LowStock=await _db.Products.Include(p=>p.Category).Where(p=>p.StockQuantity<=5).OrderBy(p=>p.StockQuantity).Take(8).ToListAsync(),
            RecentOrders=await _db.Orders.Include(o=>o.User).OrderByDescending(o=>o.PlacedAt).Take(6).ToListAsync(),
            OrdersByStatus=await _db.Orders.GroupBy(o=>o.Status).ToDictionaryAsync(g=>g.Key.ToString(),g=>g.Count())
        };
        return View(vm);
    }
}
