using GreenNest.Data;
using GreenNest.Models;
using GreenNest.Services;
using GreenNest.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace GreenNest.Controllers;
[Authorize]
public class CheckoutController : Controller
{
    private readonly ICartService _cart; private readonly IOrderService _orders; private readonly ApplicationDbContext _db;
    public CheckoutController(ICartService cart,IOrderService orders,ApplicationDbContext db){_cart=cart;_orders=orders;_db=db;}
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    private async Task<CheckoutViewModel> BuildAsync(CheckoutViewModel? vm=null)
    {
        var cart = await _cart.GetWithItemsAsync(UserId);
        var subtotal = StoreLogic.CartSubtotal(cart.Items.Select(i=>(i.Product.Price,i.Quantity)));
        vm ??= new CheckoutViewModel();
        vm.Cart = new CartViewModel{Cart=cart,Subtotal=subtotal,DeliveryFee=StoreLogic.DeliveryFee(subtotal)};
        vm.Addresses = await _db.Addresses.Where(a=>a.UserId==UserId).OrderByDescending(a=>a.IsDefault).ToListAsync();
        vm.SelectedAddressId ??= vm.Addresses.FirstOrDefault()?.Id;
        return vm;
    }
    public async Task<IActionResult> Index()
    {
        var vm = await BuildAsync();
        if (vm.Cart.Cart.Items.Count==0) { TempData["Error"]="Your cart is empty."; return RedirectToAction("Index","Cart"); }
        return View(vm);
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> PlaceOrder(CheckoutViewModel vm)
    {
        Address? delivery = null;
        if (vm.SelectedAddressId.HasValue)
            delivery = await _db.Addresses.FirstOrDefaultAsync(a=>a.Id==vm.SelectedAddressId && a.UserId==UserId);
        if (delivery == null)
        {
            if (string.IsNullOrWhiteSpace(vm.FullName)||string.IsNullOrWhiteSpace(vm.Phone)||
                string.IsNullOrWhiteSpace(vm.Line1)||string.IsNullOrWhiteSpace(vm.City))
            { ModelState.AddModelError("","Choose a saved address or complete the delivery address."); return View("Index",await BuildAsync(vm)); }
            delivery = new Address{UserId=UserId,FullName=vm.FullName,Phone=vm.Phone,Line1=vm.Line1,City=vm.City,PostalCode=vm.PostalCode};
            if (vm.SaveAddress) { _db.Addresses.Add(delivery); await _db.SaveChangesAsync(); }
        }
        try
        {
            var order = await _orders.PlaceOrderAsync(UserId,delivery);
            TempData["Success"]=$"Order {order.OrderNumber} placed. Pay cash on delivery.";
            return RedirectToAction("OrderDetails","Account",new{id=order.Id});
        }
        catch (InvalidOperationException ex) { ModelState.AddModelError("",ex.Message); return View("Index",await BuildAsync(vm)); }
    }
}
