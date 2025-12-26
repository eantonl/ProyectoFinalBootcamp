/*
    ActividadController.cs
    Controlador para la gestión de actividades.
    Incluye acciones para listar, crear, ver detalles y unirse a actividades.
*/

using Microsoft.AspNetCore.Mvc;
using ProyectoFinal.DAL;
using ProyectoFinal.Models;
using ProyectoFinal.Models.ViewModels.ActividadViewModel;
using System.Globalization;

namespace ProyectoFinal.Controllers
{
    public class ActividadController : Controller
    {
        // Dependencias de acceso a datos
        private readonly ActividadDAL _actividadDAL;
        private readonly IdiomaDAL _idiomaDAL;
        private readonly UserDAL _userDAL;

        // Constructor: inyección de dependencias
        public ActividadController(ActividadDAL actividadDAL, IdiomaDAL idiomaDAL, UserDAL userDAL)
        {
            _actividadDAL = actividadDAL;
            _idiomaDAL = idiomaDAL;
            _userDAL = userDAL;
        }

        // ======================================================
        // Utilidad: Poblar listas para el formulario de creación
        // ======================================================
        private void PoblarListasCrearActividad(CrearActividadViewModel model)
        {
            model.InteresesDisponibles = _actividadDAL.GetInteresesToAList();
            model.IdiomasDisponibles = _idiomaDAL.GetAllIdiomas();
        }

        // ======================================
        // Acción: Listado de actividades (Index)
        // ======================================
        public async Task<IActionResult> Index()
        {
            var idUsuario = HttpContext.Session.GetInt32("IdUsuario");
            if (!idUsuario.HasValue)
            {
                return RedirectToAction("Index", "Home");
            }
            var isComplete = await _userDAL.IsProfileCompleteAsync(idUsuario.Value);
            HttpContext.Session.SetString("ProfileComplete", isComplete ? "true" : "false");
            HttpContext.Session.SetString("Controls", isComplete ? "true" : "false");
            if (!isComplete)
            {
                return RedirectToAction("ModificarPerfil", "Usuario", new { id = idUsuario.Value });
            }
            var user = await _userDAL.GetByIdAsync(idUsuario.Value);
            if (user == null)
            {
                return RedirectToAction("Index", "Home");
            }
            var actividades = await _actividadDAL.GetActividadesAsync();
            var vm = actividades.Select(a => new ActividadViewModel
            {
                IdActividad = a.IdActividad,
                NomActividad = a.NomActividad,
                Resumen = a.Descripcion.Length > 120
                    ? a.Descripcion.Substring(0, 120) + "..."
                    : a.Descripcion,
                FechaTexto = a.FchActividad
                    .ToDateTime(TimeOnly.MinValue)
                    .ToString("dd/MM/yyyy", new CultureInfo("es-ES")),
                Ubicacion = a.Ubicacion,
                ImagenUrl = string.IsNullOrEmpty(a.Imagen)
                    ? "/img/Avatars/avatar.png"
                    : a.Imagen,
                AnfitrionNombre = a.FkAnfitrionNavigation?.UserName ?? "Anfitrión",
                IdiomaNombre = a.FkIdiomaNavigation?.Idioma1 ?? "",
                ParticipantsCount = a.ActividadUsuarios.Count,
                IsUserJoined = idUsuario != null &&
                    a.ActividadUsuarios.Any(u => u.FkUsuario == idUsuario)
            }).ToList();
            ViewData["SessionIdUsuario"] = idUsuario.Value;
            ViewData["SessionControls"] = HttpContext.Session.GetString("Controls");
            return View(vm);
        }

        // =========================================================
        // Acción: Mostrar formulario de creación de actividad (GET)
        // =========================================================
        [HttpGet]
        public IActionResult CrearActividad()
        {
            CrearActividadViewModel model = new CrearActividadViewModel();
            PoblarListasCrearActividad(model);
            model.FchActividad = DateOnly.FromDateTime(DateTime.Now);
            return View(model);
        }

        // =============================================
        // Acción: Procesar creación de actividad (POST)
        // =============================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CrearActividad(CrearActividadViewModel model)
        {
            var IdUsuario = HttpContext.Session.GetInt32("IdUsuario");
            model.FkAnfitrion = (int)IdUsuario;
            model.FchPublicacion = DateTime.Now;
            if (!ModelState.IsValid)
            {
                PoblarListasCrearActividad(model);
                model.FchActividad = model.FchActividad == DateOnly.FromDateTime(DateTime.Now) ? DateOnly.FromDateTime(DateTime.Now) : model.FchActividad;
                return View(model);
            }
            if (model.ImagenActividad != null)
            {
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img/imgActividad");
                var uniqueFileName = Guid.NewGuid().ToString() + "_" + model.ImagenActividad.FileName;
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    model.ImagenActividad.CopyTo(fileStream);
                }
                model.ImagenActividadURL = "/img/imgActividad/" + uniqueFileName;
            }
            else
            {
                ModelState.AddModelError("", "Error al Cargar la Imagen");
                return View(model);
            }
            if (model.Ubicacion == null)
            {
                ModelState.AddModelError("", "Falta la Ubicación");
                return View(model);
            }
            if (model.DuracionMins == null)
            {
                ModelState.AddModelError("", "Falta añadir la Duración");
                return View(model);
            }
            if (model.MaxParticipantes == null)
            {
                ModelState.AddModelError("", "Falta añadir el número máximo de Participantes");
            }
            Actividad actividad = new Actividad
            {
                FkAnfitrion = model.FkAnfitrion,
                FkIdioma = model.FkIdioma,
                FkInteres = model.FkInteres,
                NomActividad = model.NomActividad,
                Descripcion = model.Descripcion,
                FchPublicacion = model.FchPublicacion,
                FchActividad = model.FchActividad,
                Ubicacion = model.Ubicacion,
                Imagen = model.ImagenActividadURL,
                DuracionMins = model.DuracionMins,
                MaxParticipantes = model.MaxParticipantes,
            };
            if (_actividadDAL.ActividadExists(actividad.IdActividad, actividad.NomActividad, actividad.FchActividad)
                || actividad == null)
            {
                ModelState.AddModelError("", "La Actividad ya existe o hay un error en los datos proporcionados.");
                return View(model);
            }
            if (_actividadDAL.InsertarActividad(actividad))
            {
                TempData["SuccessMessage"] = "¡Actividad creada exitosamente!";
                return RedirectToAction("Index", "Actividad");
            }
            else
                return View(model);
        }

        // ================================
        // Acción: Detalle de una actividad
        // ================================
        public async Task<IActionResult> DetalleActividad(int idActividad)
        {
            Actividad actividad = await _actividadDAL.GetActividadByID(idActividad);
            if (actividad == null)
                return RedirectToAction("Index", "Actividad");
            Idioma idioma = await _idiomaDAL.GetIdiomaByID(actividad.FkIdioma);
            if (idioma == null)
                return RedirectToAction("Index", "Actividad");
            Usuario Anfitrion = await _userDAL.GetUserByIdAsync(actividad.FkAnfitrion);
            if (Anfitrion == null)
                return RedirectToAction("Index", "Actividad");
            List<ActividadUsuario> participantes = new List<ActividadUsuario>();
            participantes = _actividadDAL.GetParticipantesInActividad(actividad.IdActividad);
            DetalleActividadViewModel model = new DetalleActividadViewModel();
            model.actividadVM = actividad;
            model.IdiomaVM = idioma;
            model.AnfitrionVM = Anfitrion;
            model.ParticipantesActividad = participantes;
            return View(model);
        }

        // ==============================
        // Acción: Unirse a una actividad
        // ==============================
        public IActionResult UnirseActividad(int idActividad)
        {
            int idUsuario = (int)HttpContext.Session.GetInt32("IdUsuario");
            var participantes = _actividadDAL.GetParticipantesInActividad(idActividad);
            if (participantes.Any(p => p.FkUsuario == idUsuario))
            {
                return RedirectToAction("Index", "Actividad");
            }
            if (_actividadDAL.UnirUsuarioActividad(idActividad, idUsuario))
            {
                TempData["SuccessMessage"] = "Te has unido exitosamente a la actividad.";
                return RedirectToAction("DetalleActividad", new { idActividad = idActividad });
            }
            else
            {
                TempData["ErrorMessage"] = "Ocurrió un error al intentar unirte a la actividad. Por favor, inténtalo de nuevo.";
                return RedirectToAction("Index", "Actividad");
            }
        }
    }
}
