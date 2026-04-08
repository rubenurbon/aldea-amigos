using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using aldea_amigos.Models;

namespace aldea_amigos.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        ViewData["Theme"] = "fiesta";
        return View();
    }

    public IActionResult Fiesta()
    {
        ViewData["Theme"] = "fiesta";
        return View("Index");
    }

    public IActionResult Profesional()
    {
        ViewData["Theme"] = "profesional";
        return View("Index");
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
