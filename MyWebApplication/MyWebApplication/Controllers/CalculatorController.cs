using Microsoft.AspNetCore.Mvc;
using MyWebApplication.Models;

namespace MyWebApplication.Controllers;

public class CalculatorController : Controller
{
     public IActionResult Form()
     {
          return View();
     }
     [HttpPost]
     public IActionResult Result([FromForm] Calculator model)
     {
          if (!model.IsValid())
          {
               return View("Error");
          }
          return View(model);
     }
     
}