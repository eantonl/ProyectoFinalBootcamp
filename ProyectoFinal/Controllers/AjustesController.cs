/*
    AjustesController.cs
    Controlador para la gestión de vistas de ajustes y términos y condiciones.
    Permite mostrar la vista de términos y condiciones y la vista principal de ajustes.
*/

using Microsoft.AspNetCore.Mvc;

public class AjustesController : Controller
{
    // Acción para mostrar la vista de Términos y Condiciones
    public IActionResult TerminosCondiciones()
    {
        // Renderiza la vista ubicada en Views/Ajustes/TerminosCondiciones.cshtml
        return View("TerminosCondiciones");
    }

    // Acción para mostrar la vista principal de Ajustes
    public IActionResult Ajustes()
    {
        // Renderiza la vista ubicada en Views/Ajustes/Ajustes.cshtml
        return View();
    }
}
