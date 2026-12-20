using GreenNest.Services;
using GreenNest.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace GreenNest.Controllers;
[Authorize]
public class CartController : Controller
{
    private readonly ICartService _cart;
    public CartController(ICartService cart)=>_cart=cart;
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    public async Task<IActionResult> Index()
    {
        var cart = await _cart.GetWithItemsAsync(UserId);
        var subtotal = StoreLogic.CartSubtotal(cart.Items.Select(i=>(i.Product.Price,i.Quantity)));
        return View(new CartViewModel{Cart=cart,Subtotal=subtotal,DeliveryFee=StoreLogic.DeliveryFee(subtotal)});
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int productId,int quantity=1,string? returnUrl=null)
    {
        try { await _cart.AddAsync(UserId,productId,quantity); TempData["Success"]="Added to your cart."; }
        catch (InvalidOperationException ex) { TempData["Error"]=ex.Message; }
        // Only ever redirect back to a page on this site (e.g. the product
        // details page the item was added from, including its ?slug=...).
        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            return LocalRedirect(returnUrl);
        return RedirectToAction("Index","Shop");
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(int cartItemId,int quantity)
    {
        try { await _cart.UpdateQuantityAsync(UserId,cartItemId,quantity); }
        catch (InvalidOperationException ex) { TempData["Error"]=ex.Message; }
        return RedirectToAction(nameof(Index));
    }
    // Live cart update: called by JavaScript when the quantity changes,
    // so subtotal/delivery/total refresh without pressing an Update button.
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateQuantity(int cartItemId,int quantity)
    {
        try { await _cart.UpdateQuantityAsync(UserId,cartItemId,quantity); }
        catch (InvalidOperationException ex) { return Json(new { success=false, message=ex.Message }); }
        var cart = await _cart.GetWithItemsAsync(UserId);
        var subtotal = StoreLogic.CartSubtotal(cart.Items.Select(i=>(i.Product.Price,i.Quantity)));
        var fee = StoreLogic.DeliveryFee(subtotal);
        var item = cart.Items.FirstOrDefault(i=>i.Id==cartItemId);
        return Json(new {
            success=true,
            itemSubtotal = item==null ? 0 : item.Product.Price*item.Quantity,
            subtotal, deliveryFee=fee, total=subtotal+fee,
            cartCount = cart.Items.Sum(i=>i.Quantity)
        });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Remove(int cartItemId)
    { await _cart.RemoveAsync(UserId,cartItemId); TempData["Success"]="Item removed."; return RedirectToAction(nameof(Index)); }
}
