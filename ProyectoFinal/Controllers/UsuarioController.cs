/*
    UsuarioController.cs
    Controlador para la gestión de usuarios.
    Incluye acciones para modificar perfil, ver perfil y utilidades de manejo de imágenes de perfil.
*/

using Microsoft.AspNetCore.Mvc;
using ProyectoFinal.DAL;
using ProyectoFinal.Models.ViewModels;

namespace ProyectoFinal.Controllers
{
    public class UsuarioController : Controller
    {
        // Dependencias de acceso a datos y entorno web
        private readonly UserDAL _userDal;
        private readonly IWebHostEnvironment _env;

        // Constructor: inyección de dependencias
        public UsuarioController(UserDAL userDal, IWebHostEnvironment env)
        {
            _userDal = userDal;
            _env = env;
        }

        // ===================================================
        // Utilidad: Eliminar imagen de perfil de forma segura
        // ===================================================
        private void SafeDeleteProfileImage(string? relativeUrl)
        {
            if (string.IsNullOrWhiteSpace(relativeUrl)) return;
            var trimmed = relativeUrl.TrimStart('/').Replace("/", Path.DirectorySeparatorChar.ToString());
            var fullPath = Path.Combine(_env.WebRootPath, trimmed);
            try
            {
                if (System.IO.File.Exists(fullPath))
                {
                    System.IO.File.Delete(fullPath);
                }
            }
            catch (Exception)
            {
                // Manejo de error opcional
            }
        }

        // ==========================================================
        // Acción: Mostrar formulario de modificación de perfil (GET)
        // ==========================================================
        public async Task<IActionResult> ModificarPerfil(int id)
        {
            var user = await _userDal.GetUserByIdAsync(id);
            if (user == null) return NotFound();
            var sessionUserName = HttpContext.Session.GetString("UserName");
            var isLoggedIn = HttpContext.Session.GetInt32("IdUsuario") != null;
            // Validar que el usuario en sesión coincida con el solicitado
            if (!isLoggedIn || user.UserName != sessionUserName)
            {
                return RedirectToAction("Index", "Actividad");
            }
            // Obtener intereses y datos relacionados
            var allInterests = await _userDal.GetAllInterestsAsync();
            var userInterests = await _userDal.GetUserInterestIdsAsync(id);
            var vm = new ModificarPerfilViewModel
            {
                IdUsuario = user.IdUsuario,
                UserName = user.UserName,
                Email = user.Email,
                FchNacim = user.FchNacim?.ToDateTime(TimeOnly.MinValue),
                FkPaisOrigen = user.FkPaisOrigen,
                FkPaisResidencia = user.FkPaisResidencia,
                SobreMi = user.SobreMi,
                ProfileImageUrl = string.IsNullOrEmpty(user.FotoPerfil) ? "/img/Rajesh.webp" : user.FotoPerfil,
                JustVisiting = true,
                Countries = await _userDal.GetCountriesAsync(),
                Languages = await _userDal.GetLanguagesAsync(),
                SelectedLanguageIds = await _userDal.GetUserLanguageIdsAsync(id),
                Intereses = allInterests,
                SelectedInteresIds = userInterests
            };
            return View(vm);
        }

        // ==============================================
        // Acción: Procesar modificación de perfil (POST)
        // ==============================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ModificarPerfil(ModificarPerfilViewModel model)
        {
            try
            {
                // Validar selección de intereses
                if (model.SelectedInteresIds == null || model.SelectedInteresIds.Count == 0)
                {
                    ModelState.AddModelError("SelectedInteresIds", "Debes seleccionar al menos un interés.");
                }
                else if (model.SelectedInteresIds.Count > 5)
                {
                    ModelState.AddModelError("SelectedInteresIds", "No puedes seleccionar más de 5 intereses.");
                }
                if (model.SelectedInteresIds == null)
                {
                    model.SelectedInteresIds = new List<int>();
                }
                if (!ModelState.IsValid)
                {
                    model.Countries = await _userDal.GetCountriesAsync();
                    model.Languages = await _userDal.GetLanguagesAsync();
                    model.Intereses = await _userDal.GetAllInterestsAsync();
                    return View(model);
                }
                var sessionId = HttpContext.Session.GetInt32("IdUsuario");
                var isLoggedIn = sessionId.HasValue;
                // Validar que el usuario en sesión coincida con el modelo
                if (!isLoggedIn || model.IdUsuario != sessionId.Value)
                {
                    return RedirectToAction("Actividad", "Index");
                }
                // Validar edad mínima
                if (model.FchNacim.HasValue)
                {
                    var edad = DateTime.Today.Year - model.FchNacim.Value.Year;
                    if (model.FchNacim.Value.Date > DateTime.Today.AddYears(-edad)) edad--;
                    if (edad < 18)
                    {
                        ModelState.AddModelError("FchNacim", "Debes tener al menos 18 años.");
                    }
                }
                if (!ModelState.IsValid)
                {
                    model.Countries = await _userDal.GetCountriesAsync();
                    model.Languages = await _userDal.GetLanguagesAsync();
                    model.Intereses = await _userDal.GetAllInterestsAsync();
                    return View(model);
                }
                var user = await _userDal.GetUserByIdAsync(model.IdUsuario);
                if (user == null)
                {
                    return NotFound();
                }
                user.Email = model.Email;
                user.FchNacim = model.FchNacim.HasValue ? DateOnly.FromDateTime(model.FchNacim.Value) : null;
                user.FkPaisOrigen = model.FkPaisOrigen;
                user.FkPaisResidencia = model.FkPaisResidencia;
                user.SobreMi = model.SobreMi;
                // Manejo de imagen de perfil
                var baseDir = Path.Combine(_env.WebRootPath, "img", "profile");
                Directory.CreateDirectory(baseDir);
                if (model.ProfileImageFile != null && model.ProfileImageFile.Length > 0)
                {
                    var ext = Path.GetExtension(model.ProfileImageFile.FileName).ToLowerInvariant();
                    var allowed = new[] { ".jpg", ".jpeg", ".png", ".webp" };
                    if (!allowed.Contains(ext))
                    {
                        ModelState.AddModelError("ProfileImageFile", "Formato de imagen no permitido.");
                        return View(model);
                    }
                    foreach (var aext in allowed)
                    {
                        SafeDeleteProfileImage($"/img/profile/{model.IdUsuario}{aext}");
                    }
                    var fileName = $"{model.IdUsuario}{ext}";
                    var savePath = Path.Combine(baseDir, fileName);
                    using (var stream = new FileStream(savePath, FileMode.Create))
                    {
                        await model.ProfileImageFile.CopyToAsync(stream);
                    }
                    user.FotoPerfil = $"/img/profile/{fileName}";
                }
                else
                {
                    if (string.IsNullOrEmpty(user.FotoPerfil))
                        user.FotoPerfil = "/img/Rajesh.webp";
                }
                await _userDal.UpdateUserAsync(user);
                await _userDal.UpdateUserLanguagesAsync(model.IdUsuario, model.SelectedLanguageIds);
                await _userDal.UpdateUserInterestsAsync(model.IdUsuario, model.SelectedInteresIds);
                var complete = await _userDal.IsProfileCompleteAsync(model.IdUsuario);
                HttpContext.Session.SetString("ProfileComplete", complete ? "true" : "false");
                HttpContext.Session.SetString("Controls", complete ? "true" : "blocked");
                HttpContext.Session.SetString("ProfileImageUrl", user.FotoPerfil ?? "/img/Rajesh.webp");
                if (!model.JustVisiting)
                    return RedirectToAction("Index", "Actividad");
                return RedirectToAction("PerfilUsuario", new { id = model.IdUsuario });
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "Error al guardar el perfil.");
                return View(model);
            }
        }

        // =============================
        // Acción: Ver perfil de usuario
        // =============================
        public async Task<IActionResult> PerfilUsuario(int id)
        {
            var vm = await _userDal.GetPerfilUsuarioAsync(id, HttpContext.Session.GetInt32("IdUsuario"));
            if (vm == null) return NotFound();
            return View(vm);
        }
    }
}
