using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Diagnostics;
using HandsOnLab.ASPCoreClient.Models;

public class HomeController : Controller
{
    public IActionResult Index() => View();
    public IActionResult Privacy() => View();
    [HttpGet]
    public IActionResult AdminLogin()
    {
        return View();
    }
    [HttpPost]
    public IActionResult AdminLogin(string username, string password)
    {
        // login statis, misal username: admin, password: admin123
        if (username == "admin" && password == "admin123")
        {
            HttpContext.Session.SetString("IsAdmin", "true");
            return RedirectToAction("Index");
        }
        ViewBag.Error = "Username atau password salah!";
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() =>
        View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        // Cek session admin sebelum akses Index
        if (context.ActionDescriptor.RouteValues["action"] == "Index")
        {
            if (HttpContext.Session.GetString("IsAdmin") != "true")
            {
                context.Result = RedirectToAction("AdminLogin");
            }
        }
        base.OnActionExecuting(context);
    }
}
