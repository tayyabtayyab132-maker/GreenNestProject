using GreenNest.Data;
using GreenNest.Models;
using GreenNest.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GreenNest.Areas.Admin.Controllers;
[Area("Admin"), Authorize(Roles="Admin")]
public class OrdersController : Controller
{
    private readonly ApplicationDbContext _db; private readonly IOrderService _orders;
    public OrdersController(ApplicationDbContext db,IOrderService orders){_db=db;_orders=orders;}
    public async Task<IActionResult> Index(OrderStatus? status)
    {
        var q=_db.Orders.Include(o=>o.User).Include(o=>o.Items).Include(o=>o.Payment).AsQueryable();
        if(status.HasValue)q=q.Where(o=>o.Status==status);
        ViewData["Status"]=status;
        return View(await q.OrderByDescending(o=>o.PlacedAt).ToListAsync());
    }
    public async Task<IActionResult> Details(int id)
    {
        var o=await _db.Orders.Include(x=>x.User).Include(x=>x.Items).Include(x=>x.Payment)
            .FirstOrDefaultAsync(x=>x.Id==id);
        return o==null?NotFound():View(o);
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(int id,OrderStatus status)
    {
        try{await _orders.UpdateStatusAsync(id,status);TempData["Success"]="Order status updated.";}
        catch(InvalidOperationException ex){TempData["Error"]=ex.Message;}
        return RedirectToAction(nameof(Details),new{id});
    }
}
