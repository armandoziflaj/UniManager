using Microsoft.AspNetCore.Mvc;
using ProjectModelViewController.Models;

namespace ProjectModelViewController.Controllers;


public class AccountController(ApplicationDbContext context) : Controller
{
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Login(LoginViewModel model)
    {
        var user = context.Users.FirstOrDefault(u => u.Username == model.Username);

        if (user == null)
        {
            TempData["ErrorMessage"] = "Username is incorrect";
            return View(model);
        }
        
        if (user.Password != model.Password)
        {
            TempData["ErrorMessage"] = "Password is incorrect";
            return View(model);
        }
        
        TempData["SuccessMessage"] = "Welcome back, " + user.Username;
        return RedirectToAction("Index", "Home");
    }
}