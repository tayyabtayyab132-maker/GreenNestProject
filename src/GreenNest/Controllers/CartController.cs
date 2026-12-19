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
        return Redirect(returnUrl ?? Url.Action("Index","Shop")!);
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(int cartItemId,int quantity)
    {
        try { await _cart.UpdateQuantityAsync(UserId,cartItemId,quantity); }
        catch (InvalidOperationException ex) { TempData["Error"]=ex.Message; }
        return RedirectToAction(nameof(Index));
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Remove(int cartItemId)
    { await _cart.RemoveAsync(UserId,cartItemId); TempData["Success"]="Item removed."; return RedirectToAction(nameof(Index)); }
}
