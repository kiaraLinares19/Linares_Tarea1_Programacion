using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Linares_Tarea1_Programacion.Models;

namespace Linares_Tarea1_Programacion.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        // Pasa un nuevo modelo Jugador a la vista para el primer renderizado.
        return View(new Jugador());
    }
    
    [HttpPost]
    public IActionResult Index(Jugador jugador)
    {
        if (ModelState.IsValid)
        {
            ViewBag.MensajeExito = $"Muchas gracias {jugador.Nombre} por haberte registrado como jugador de LOL";
        }
        
        return View(jugador); 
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