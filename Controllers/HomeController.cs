using Microsoft.AspNetCore.Mvc;

namespace TiendaApp.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => View();
}
