/*
    HomeController.cs
    Controlador para la gestión de la página principal, login/registro y utilidades administrativas.
    Incluye acciones para mostrar la página de inicio, cerrar sesión y restaurar contraseñas.
*/

using Microsoft.AspNetCore.Mvc;
using ProyectoFinal.DAL;
using ProyectoFinal.Models;
using System.Security.Cryptography;
using System.Text;

namespace ProyectoFinal.Controllers
{
    public class HomeController : Controller
    {
        // Dependencia de acceso a datos de usuario
        private readonly UserDAL _userDal;

        // Constructor: inyección de dependencias
        public HomeController(UserDAL userDal)
        {
            _userDal = userDal;
        }

        // =========================================
        // Acción: Página de inicio (login/registro)
        // =========================================
        public IActionResult Index()
        {
            // ** UTILIZAR SOLO EN ENTORNOS NO PRODUCTIVOS **
            // Descomentar para recalcular las contraseñas y salt a todos los usuarios.
            // Se establece "Sql#123456789" como contraseña.
            //*
            //RestaurarPasswords();
            //*

            // Si el usuario está logueado, redirigir a Actividad/Index
            var idUsuario = HttpContext.Session.GetInt32("IdUsuario");
            if (idUsuario.HasValue)
            {
                return RedirectToAction("Index", "Actividad");
            }
            // Mostrar vista de login/registro
            return View();
        }

        // =====================
        // Acción: Cerrar sesión
        // =====================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            // Limpiar la sesión y redirigir a la página de inicio
            HttpContext.Session.Clear();
            return RedirectToAction("Index");
        }

        // ====================================================================
        // Utilidad administrativa: Restaurar contraseñas de todos los usuarios
        // ====================================================================
        // ** UTILIZAR SOLO DE SER NECESARIO **
        public void RestaurarPasswords()
        {
            // Obtiene todos los usuarios y actualiza su contraseña a un valor fijo
            List<Usuario> todosUsuarios = _userDal.GetAllUsers().ToList();
            foreach (var user in todosUsuarios)
            {
                CreatePasswordHash("Sql#123456789", out byte[] hash, out byte[] salt);
                _userDal.ActualizarContraseña(user, hash, salt);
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
    }
}