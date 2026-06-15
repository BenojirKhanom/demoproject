using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

public class AccountController : Controller
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly SignInManager<IdentityUser> _signInManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public AccountController(
        UserManager<IdentityUser> userManager,
        SignInManager<IdentityUser> signInManager,
        RoleManager<IdentityRole> roleManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _roleManager = roleManager;
    }

    // ================= CREATE USER PAGE =================
    public IActionResult Register()
    {
        ViewBag.Roles = _roleManager.Roles.ToList();
        var users = _userManager.Users.ToList();
        return View(users);
    }

    //[HttpPost]
    //public async Task<IActionResult> Register(string username, string password, string role)
    //{
    //    var user = new IdentityUser
    //    {
    //        UserName = username
    //    };

    //    var result = await _userManager.CreateAsync(user, password);

    //    if (result.Succeeded)
    //    {
    //        await _userManager.AddToRoleAsync(user, role);
    //    }

    //    return RedirectToAction("Register");
    //}

    [HttpPost]
    public async Task<IActionResult> Register(string username, string password, string role)
    {
        var user = new IdentityUser
        {
            UserName = username
        };

        await _userManager.CreateAsync(user, password);

        await _userManager.AddToRoleAsync(user, role);

        return RedirectToAction("Register");
    }



    // ================= LOGIN =================
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(string username, string password)
    {
        var result = await _signInManager.PasswordSignInAsync(
            username, password, false, false);

        if (result.Succeeded)
        {
            return RedirectToAction("Register");
        }

        ViewBag.Error = "Invalid login";
        return View();
    }

    // ================= LOGOUT =================
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Login");
    }
}