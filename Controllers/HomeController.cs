using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PrimerProyecto.Models;

namespace PrimerProyecto.Controllers;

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

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Index");
    }
     [HttpPost]
    //
    public IActionResult LogInGuardar(string UserName, string Contrasena)
    {
        int id = BD.Login(UserName, Contrasena);

        if (id != -1) //porque en el metodo logIn chequeo que si es incorrecto id = -1  
        {
            //misma logica que el signUp
            HttpContext.Session.SetString("idUsuario", id.ToString());
            ViewBag.Usuario = BD.GetUsuario(id);

          
                return View("Landing");
            
        }
        else
        {
            ViewBag.Error = "Login incorrecto";
            return View("Login");
        }
    }



    //CONTROLLERS COMPARTIDOS CON EGRESADOS Y ESTUDIANTES

    public IActionResult InfoUsuario()
    {
        int idUsuario = int.Parse(HttpContext.Session.GetString("idUser"));
        ViewBag.Usuario = BD.verInfoUsuario(idUsuario);
        return View("Perfil");
    }


    
    public IActionResult SignUpGuardar(string Nombre, string Apellido, string Username, string Nacionalidad, int DNI, string contrasenia)
    {
        // registrar al usuario y obtener su ID
        int id = BD.RegistrarUsuario(Nombre, Apellido, Username,  Nacionalidad, DNI, contrasenia);

        HttpContext.Session.SetString("idUsuario", id.ToString());

        var usuario = BD.GetUsuario(id); 
        
            return View("Landing");
        
       
    }



      public IActionResult LogIn()
    {      
        return View("LogIn");
    }


      public IActionResult SignUp()
    {      
        return View("SignUp");
    }







      public IActionResult Palabras()
    {
         ViewBag.Palabra = BD.Palabras();
        return View("Palabras");
    }


      public IActionResult Ubicaciones()
    {
         ViewBag.Ubicaciones = BD.Ubicaciones();
        return View("Ubicaciones");
    }


      public IActionResult Documentación()
    {
         ViewBag.Doc = BD.Documentaciones();
        return View("Documentaciones");
    }

      public IActionResult Guias()
    {
         ViewBag.Guia = BD.Guias();
        return View("Guias");
    }
       public IActionResult InfoGuia(int GuiaID)
    {
         ViewBag.Guia = BD.InfoGuia( GuiaID);
        return View("GuiasInfo");
    }
    
      public IActionResult Trabajos()
    {
         ViewBag.Trabajo = BD.Trabajos();
        return View("Trabajos");
    }
       public IActionResult InfoTrabajo(int TrabajoID)
    {
         ViewBag.Trabajo = BD.InfoTrabajo( TrabajoID);
        return View("TrabajoIndo");
    }

}
