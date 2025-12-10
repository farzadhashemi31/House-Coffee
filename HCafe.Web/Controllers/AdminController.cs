using Hcafe.Service.Contraxts;
using Microsoft.AspNetCore.Mvc;

namespace HCafe.Web.Controllers;

public class AdminController : Controller
{
    private bool IsAdmin() => HttpContext.Session.GetString("isAdmin") == "true";
    
    public IActionResult Login() => View();

    [HttpPost]
    public IActionResult Login(string username, string password)
    {
        if (username == "hcadmin" && password == "poriafd2025")
        {
            HttpContext.Session.SetString("isAdmin", "true");
            return RedirectToAction("Btn");
        }

        return View();
    }

    public IActionResult Btn()
    {
        if (!IsAdmin()) return RedirectToAction("Login");
        return View();
    }

    public IActionResult TablePager()
    {
        if (!IsAdmin()) return RedirectToAction("Login");
        return View();
    }
    

}
