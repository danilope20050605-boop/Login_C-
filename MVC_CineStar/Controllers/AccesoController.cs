using Microsoft.AspNetCore.Mvc;
using MVC_CineStar.Models;

namespace MVC_CineStar.Controllers;

public class AccesoController : Controller
{
    private readonly UsuarioDAO dao;
    public AccesoController(IConfiguration config) => dao = new(config.GetConnectionString("CadenaSQL"));

    public IActionResult Login() => View();
    public IActionResult Registro() => View();

    [HttpPost]
    public IActionResult Registrar(Usuario o)
    {
        if (dao.Registrar(o)) return RedirectToAction("Login");
        ViewBag.Error = "Error al registrar";
        return View("Registro");
    }

    [HttpPost]
    public IActionResult Entrar(string correo, string clave)
    {
        var u = dao.Validar(correo, clave);
        if (u == null) { ViewBag.Error = "El correo o la contraseña son incorrectos. Por favor, inténtalo de nuevo."; return View("Login"); }

        HttpContext.Session.SetString("usuario", u.Nombre);
        return RedirectToAction("Index", "Home");
    }

    public IActionResult Salir()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Login");
    }
}