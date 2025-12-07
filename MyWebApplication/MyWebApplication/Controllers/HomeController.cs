using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MyWebApplication.Models;

namespace MyWebApplication.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }
    
    public IActionResult About()
    {
        return View();
    }
    
    public IActionResult Calculator(Operators op, double? a, double? b)
    {
        ViewBag.Op = op;
        ViewBag.A = a;
        ViewBag.B = b;
       
        if (a is null || b is null)
        {
            ViewBag.Error = "Brak parametru a lub b!";
            return View();
        }

        double result;

        switch (op)
        {
            case Operators.Add:
                result = a.Value + b.Value;
                break;
            case Operators.Sub:
                result = a.Value - b.Value;
                break;
            case Operators.Mul:
                result = a.Value * b.Value;
                break;
            case Operators.Div:
                result = a.Value / b.Value;
                break;
            default:
                ViewBag.Error = "Nieznany operator!";
                return View();
        }

        ViewBag.Result = result;
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}