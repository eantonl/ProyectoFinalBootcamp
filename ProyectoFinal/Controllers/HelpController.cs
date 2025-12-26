/*
    HelpController.cs
    Controlador para la gestión de la vista de ayuda.
    Permite mostrar la página de ayuda accesible para todos los usuarios.
*/

using Microsoft.AspNetCore.Mvc;

namespace ProyectoFinal.Controllers
{
    public class HelpController : Controller
    {
        // Acción para mostrar la vista de ayuda
        public IActionResult Help()
        {
            // Renderiza la vista ubicada en Views/Help/Help.cshtml
            return View();
        }
    }
}
