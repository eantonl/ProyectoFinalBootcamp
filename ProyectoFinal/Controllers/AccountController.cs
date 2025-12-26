/*
    AccountController.cs
    Controlador para la gestión de autenticación y registro de usuarios.
    Incluye acciones para login, registro y utilidades de hash de contraseñas.
*/

using Microsoft.AspNetCore.Mvc;
using ProyectoFinal.DAL;
using ProyectoFinal.Models;
using ProyectoFinal.Models.ViewModels;
using System.Security.Cryptography;
using System.Text;

namespace ProyectoFinal.Controllers
{
    public class AccountController : Controller
    {
        // Dependencias de acceso a datos y logging
        private readonly UserDAL _userDal;
        private readonly ILogger<AccountController> _logger;

        // Constructor: inyección de dependencias
        public AccountController(UserDAL userDal, ILogger<AccountController> logger)
        {
            _userDal = userDal;
            _logger = logger;
        }

        // ========================
        // Acción: Login de usuario
        // ========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login([FromBody] LoginViewModel model)
        {
            // Validación de datos de entrada
            if (model == null || string.IsNullOrWhiteSpace(model.Correo) || string.IsNullOrWhiteSpace(model.Password))
                return BadRequest("Datos de login incompletos");

            // Buscar usuario por email
            var user = await _userDal.GetUserByEmailAsync(model.Correo);
            if (user == null)
                return BadRequest("Usuario no encontrado");

            // Verificar contraseña
            if (!VerifyPassword(model.Password, user.PasswordHash, user.PasswordSalt))
                return BadRequest("Combinación email/contraseña inválida");

            // Comprobar si el perfil está completo
            var isComplete = await _userDal.IsProfileCompleteAsync(user.IdUsuario);

            // Guardar datos relevantes en sesión
            HttpContext.Session.SetInt32("IdUsuario", user.IdUsuario);
            HttpContext.Session.SetString("UserName", user.UserName ?? "Usuario");
            HttpContext.Session.SetString("UserEmail", user.Email ?? "");
            HttpContext.Session.SetString("ProfileComplete", isComplete ? "true" : "false");
            HttpContext.Session.SetString("Controls", isComplete ? "true" : "blocked");

            // Guardar imagen de perfil en sesión
            var perfil = await _userDal.GetPerfilUsuarioAsync(user.IdUsuario, user.IdUsuario);
            if (perfil != null)
            {
                HttpContext.Session.SetString("ProfileImageUrl", perfil.ProfileImageUrl);
            }
            else
            {
                HttpContext.Session.SetString("ProfileImageUrl", "/img/Rajesh.webp");
            }

            // Respuesta JSON para el frontend
            return Json(new { profileComplete = isComplete, id = user.IdUsuario });
        }

        // ===========================
        // Acción: Registro de usuario
        // ===========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register([FromBody] RegisterViewModel model)
        {
            // Validación de datos de entrada
            if (model == null || string.IsNullOrWhiteSpace(model.UserName) ||
                string.IsNullOrWhiteSpace(model.Correo) || string.IsNullOrWhiteSpace(model.Password))
                return BadRequest("Datos de registro incompletos");

            // Validar unicidad de usuario y correo antes de crear el usuario
            if (await _userDal.UserNameExistsAsync(model.UserName))
            {
                _logger.LogWarning("El nombre de usuario ya existe: {UserName}", model.UserName);
                return BadRequest("Error en el registro. Intenta nuevamente.");
            }
            if (await _userDal.EmailExistsAsync(model.Correo))
            {
                _logger.LogWarning("El correo ya está registrado: {Email}", model.Correo);
                return BadRequest("Error en el registro. Intenta nuevamente.");
            }

            try
            {
                _logger.LogInformation("Intentando registrar usuario: {UserName}, Email: {Email}", model.UserName, model.Correo);

                // Crear hash y salt para la contraseña
                CreatePasswordHash(model.Password, out byte[] hash, out byte[] salt);

                // Crear entidad usuario
                var usuario = new Usuario
                {
                    UserName = model.UserName,
                    Email = model.Correo,
                    PasswordHash = hash,
                    PasswordSalt = salt,
                    FchCreacion = System.DateTime.Now
                };

                // Guardar usuario en la base de datos
                await _userDal.CreateUserAsync(usuario);

                // Comprobar si el perfil está completo
                var isComplete = await _userDal.IsProfileCompleteAsync(usuario.IdUsuario);

                // Guardar datos relevantes en sesión
                HttpContext.Session.SetInt32("IdUsuario", usuario.IdUsuario);
                HttpContext.Session.SetString("UserName", usuario.UserName ?? "Usuario");
                HttpContext.Session.SetString("UserEmail", usuario.Email ?? "");
                HttpContext.Session.SetString("ProfileComplete", isComplete ? "true" : "false");
                HttpContext.Session.SetString("Controls", isComplete ? "true" : "blocked");

                // Guardar imagen de perfil en sesión
                var perfil = await _userDal.GetPerfilUsuarioAsync(usuario.IdUsuario, usuario.IdUsuario);
                if (perfil != null)
                {
                    HttpContext.Session.SetString("ProfileImageUrl", perfil.ProfileImageUrl);
                }
                else
                {
                    HttpContext.Session.SetString("ProfileImageUrl", "/img/Rajesh.webp");
                }

                // Respuesta JSON para el frontend
                return Json(new { profileComplete = isComplete, id = usuario.IdUsuario });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogError(ex, "Error de operación inválida durante el registro: {Message}", ex.Message);
                return BadRequest("Error en el registro. Intenta nuevamente.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error inesperado durante el registro.");
                return StatusCode(500, "Error interno del servidor.");
            }
        }

        // ===========================================
        // Utilidad: Crear hash y salt para contraseña
        // ===========================================
        private static void CreatePasswordHash(string password, out byte[] hash, out byte[] salt)
        {
            salt = new byte[16];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(salt);
            using var hmac = new HMACSHA256(salt);
            hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
        }

        // ==============================
        // Utilidad: Verificar contraseña
        // ==============================
        private static bool VerifyPassword(string password, byte[] storedHash, byte[] storedSalt)
        {
            using var hmac = new HMACSHA256(storedSalt);
            var computedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
            return computedHash.SequenceEqual(storedHash);
        }
    }
}