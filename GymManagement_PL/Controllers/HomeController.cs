using Microsoft.AspNetCore.Mvc;

namespace GymManagement_PL.Controllers;

public class HomeController : Controller
{
    // GET
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy() => View();

    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public IActionResult Error() => Problem();
}
