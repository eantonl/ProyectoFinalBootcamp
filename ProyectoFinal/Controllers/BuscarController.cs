/*
    BuscarController.cs
    Controlador para la búsqueda de actividades y usuarios.
    Proporciona un endpoint para autocompletado utilizado en la barra de búsqueda.
*/

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoFinal.Models;
namespace ProyectoFinal.Controllers
{
    public class BuscarController : Controller
    {
        // Contexto de base de datos
        private readonly IntercambioCulturalContext _context;

        // Constructor: inyección de contexto
        public BuscarController(IntercambioCulturalContext context)
        {
            _context = context;
        }

        // ================================================
        // Acción: Autocomplete para actividades y usuarios
        // ================================================
        [HttpGet]
        public async Task<IActionResult> Autocomplete(string q)
        {
            // Validación de consulta vacía
            if (string.IsNullOrWhiteSpace(q))
                return Json(new { actividades = Array.Empty<object>(), usuarios = Array.Empty<object>() });

            // Búsqueda de actividades que coincidan con el término
            var actividades = await _context.Actividads
                .Include(a => a.FkAnfitrionNavigation)
                .Where(a => a.NomActividad.Contains(q))
                .Select(a => new
                {
                    id = a.IdActividad,
                    nombre = a.NomActividad,
                    imagen = string.IsNullOrEmpty(a.Imagen)
                        ? "/img/avatars/default-actividad.png"
                        : a.Imagen,
                    anfitrion = a.FkAnfitrionNavigation.UserName,
                    url = Url.Action("DetalleActividad", "Actividad", new { idActividad = a.IdActividad })
                })
                .Take(5)
                .ToListAsync();

            // Búsqueda de usuarios que coincidan con el término
            var usuarios = await _context.Usuarios
                .Where(u => u.UserName.Contains(q))
                .Select(u => new
                {
                    id = u.IdUsuario,
                    nombre = u.UserName,
                    avatar = string.IsNullOrEmpty(u.FotoPerfil)
                        ? "/img/avatars/default-user.png"
                        : u.FotoPerfil,
                    url = Url.Action("PerfilUsuario", "Usuario", new { id = u.IdUsuario })
                })
                .Take(5)
                .ToListAsync();

            // Devuelve resultados en formato JSON
            return Json(new { actividades, usuarios });
        }
    }
}
