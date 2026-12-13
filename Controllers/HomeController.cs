using Microsoft.AspNetCore.Mvc;
namespace DWCC_Document_System.Controllers;
public class HomeController : Controller
{
    public IActionResult Index() => User.Identity?.IsAuthenticated == true ? RedirectToAction("Index", "Dashboard") : RedirectToAction("Login", "Account");
    public IActionResult Error() => View();
}
