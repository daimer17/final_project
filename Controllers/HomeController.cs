using Microsoft.AspNetCore.Mvc;

namespace OneTimeSecret.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => View();
}