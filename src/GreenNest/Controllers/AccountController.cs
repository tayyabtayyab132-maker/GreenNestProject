using GreenNest.Data;
using GreenNest.Models;
using GreenNest.Services;
using GreenNest.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace GreenNest.Controllers;
public class AccountController : Controller
{
    private readonly UserManager<ApplicationUser> _users;
    private readonly SignInManager<ApplicationUser> _signIn;
    private readonly ApplicationDbContext _db;
    private readonly IOrderService _orders;
    public AccountController(UserManager<ApplicationUser> users,SignInManager<ApplicationUser> signIn,
        ApplicationDbContext db,IOrderService orders){_users=users;_signIn=signIn;_db=db;_orders=orders;}
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpGet] public IActionResult Register() => View(new RegisterViewModel());
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);
        var user = new ApplicationUser{UserName=vm.Email,Email=vm.Email,FullName=vm.FullName};
        var result = await _users.CreateAsync(user,vm.Password);
        if (!result.Succeeded) { foreach(var e in result.Errors) ModelState.AddModelError("",e.Description); return View(vm); }
        await _users.AddToRoleAsync(user,"Customer");
        _db.CustomerProfiles.Add(new CustomerProfile{UserId=user.Id,FullName=vm.FullName});
        await _db.SaveChangesAsync();
        await _signIn.SignInAsync(user,false);
        TempData["Success"]="Welcome to GreenNest.";
        return RedirectToAction("Index","Home");
    }
    [HttpGet] public IActionResult Login(string? returnUrl=null){ViewData["ReturnUrl"]=returnUrl;return View(new LoginViewModel());}
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel vm,string? returnUrl=null)
    {
        if (!ModelState.IsValid) return View(vm);
        var result = await _signIn.PasswordSignInAsync(vm.Email,vm.Password,vm.RememberMe,lockoutOnFailure:true);
        if (!result.Succeeded)
        { ModelState.AddModelError("",result.IsLockedOut?"Account locked. Try again later.":"Invalid email or password."); return View(vm); }
        var user = await _users.FindByEmailAsync(vm.Email);
        if (user != null && await _users.IsInRoleAsync(user,"Admin"))
            return RedirectToAction("Index","Dashboard",new{area="Admin"});
        return Redirect(returnUrl ?? Url.Action("Index","Home")!);
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout(){await _signIn.SignOutAsync();return RedirectToAction("Index","Home");}
    public IActionResult AccessDenied() => View();

    [Authorize]
    public async Task<IActionResult> Profile()
    {
        var user = await _users.GetUserAsync(User);
        var profile = await _db.CustomerProfiles.FirstOrDefaultAsync(p=>p.UserId==UserId);
        return View(new ProfileViewModel{FullName=profile?.FullName??user!.FullName,Email=user!.Email??"",Phone=profile?.Phone,
            Addresses=await _db.Addresses.Where(a=>a.UserId==UserId).OrderByDescending(a=>a.IsDefault).ToListAsync()});
    }
    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Profile(ProfileViewModel vm)
    {
        if (!ModelState.IsValid) { vm.Addresses=await _db.Addresses.Where(a=>a.UserId==UserId).ToListAsync(); return View(vm); }
        var user = await _users.GetUserAsync(User); user!.FullName=vm.FullName; await _users.UpdateAsync(user);
        var profile = await _db.CustomerProfiles.FirstOrDefaultAsync(p=>p.UserId==UserId);
        if (profile==null){profile=new CustomerProfile{UserId=UserId};_db.CustomerProfiles.Add(profile);}
        profile.FullName=vm.FullName; profile.Phone=vm.Phone; profile.UpdatedAt=DateTime.UtcNow;
        await _db.SaveChangesAsync(); TempData["Success"]="Profile updated.";
        return RedirectToAction(nameof(Profile));
    }
    [Authorize] public IActionResult AddAddress() => View("AddressForm",new AddressViewModel());
    [Authorize]
    public async Task<IActionResult> EditAddress(int id)
    {
        var a = await _db.Addresses.FirstOrDefaultAsync(x=>x.Id==id&&x.UserId==UserId);
        if(a==null)return NotFound();
        return View("AddressForm",new AddressViewModel{Id=a.Id,FullName=a.FullName,Phone=a.Phone,Line1=a.Line1,City=a.City,PostalCode=a.PostalCode,IsDefault=a.IsDefault});
    }
    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveAddress(AddressViewModel vm)
    {
        if(!ModelState.IsValid)return View("AddressForm",vm);
        Address a;
        if(vm.Id==0){a=new Address{UserId=UserId};_db.Addresses.Add(a);}
        else{a=await _db.Addresses.FirstOrDefaultAsync(x=>x.Id==vm.Id&&x.UserId==UserId)??throw new InvalidOperationException("Address not found.");}
        a.FullName=vm.FullName;a.Phone=vm.Phone;a.Line1=vm.Line1;a.City=vm.City;a.PostalCode=vm.PostalCode;
        if(vm.IsDefault){foreach(var o in await _db.Addresses.Where(x=>x.UserId==UserId).ToListAsync())o.IsDefault=false;a.IsDefault=true;}
        await _db.SaveChangesAsync();TempData["Success"]="Address saved.";
        return RedirectToAction(nameof(Profile));
    }
    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteAddress(int id)
    {
        var a=await _db.Addresses.FirstOrDefaultAsync(x=>x.Id==id&&x.UserId==UserId);
        if(a!=null){_db.Addresses.Remove(a);await _db.SaveChangesAsync();TempData["Success"]="Address deleted.";}
        return RedirectToAction(nameof(Profile));
    }
    [Authorize] public IActionResult ChangePassword() => View(new ChangePasswordViewModel());
    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(ChangePasswordViewModel vm)
    {
        if(!ModelState.IsValid)return View(vm);
        var user=await _users.GetUserAsync(User);
        var result=await _users.ChangePasswordAsync(user!,vm.CurrentPassword,vm.NewPassword);
        if(!result.Succeeded){foreach(var e in result.Errors)ModelState.AddModelError("",e.Description);return View(vm);}
        await _signIn.RefreshSignInAsync(user!);TempData["Success"]="Password changed.";
        return RedirectToAction(nameof(Profile));
    }
    [Authorize]
    public async Task<IActionResult> Orders() => View(await _db.Orders.Include(o=>o.Items).Include(o=>o.Payment)
        .Where(o=>o.UserId==UserId).OrderByDescending(o=>o.PlacedAt).ToListAsync());
    [Authorize]
    public async Task<IActionResult> OrderDetails(int id)
    {
        var order=await _db.Orders.Include(o=>o.Items).Include(o=>o.Payment)
            .FirstOrDefaultAsync(o=>o.Id==id&&o.UserId==UserId);
        return order==null?NotFound():View(order);
    }
    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelOrder(int id)
    {
        try{await _orders.CancelAsync(id,UserId,false);TempData["Success"]="Order cancelled and stock restored.";}
        catch(Exception ex) when(ex is InvalidOperationException or UnauthorizedAccessException){TempData["Error"]=ex.Message;}
        return RedirectToAction(nameof(OrderDetails),new{id});
    }
}
