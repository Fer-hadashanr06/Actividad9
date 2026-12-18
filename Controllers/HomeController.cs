using Microsoft.AspNetCore.Mvc;

namespace TiendaApp.Controllers;

// Sin [Authorize]: la página de inicio es pública
public class HomeController : Controller
{
    public IActionResult Index() => View();
}
