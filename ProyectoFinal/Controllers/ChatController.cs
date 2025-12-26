/*
    ChatController.cs
    Controlador para la gestión del chat grupal de actividades.
    Permite mostrar el chat, enviar mensajes y construir el modelo de vista del chat.
*/

using Microsoft.AspNetCore.Mvc;
using ProyectoFinal.DAL;
using ProyectoFinal.Models;
using ProyectoFinal.Models.ViewModels.ChatViewModel;

namespace ProyectoFinal.Controllers
{
    public class ChatController : Controller
    {
        // Dependencia para acceso a mensajes
        private readonly MensajeDAL _mensajeDal;

        // Constructor: inyección de dependencias
        public ChatController(MensajeDAL mensajeDal)
        {
            _mensajeDal = mensajeDal;
        }

        // =================================
        // Acción: Mostrar chat grupal (GET)
        // =================================
        [HttpGet]
        public async Task<IActionResult> Chat(int idActividad)
        {
            // Validar sesión de usuario
            var sessionUserId = HttpContext.Session.GetInt32("IdUsuario");
            if (sessionUserId == null)
            {
                return RedirectToAction("Index", "Home");
            }
            // Validar existencia de la actividad
            if (!await _mensajeDal.ActivityExistsAsync(idActividad))
            {
                return NotFound();
            }
            // Validar acceso del usuario a la actividad
            if (!await _mensajeDal.UserHasAccessAsync(idActividad, sessionUserId.Value))
            {
                return RedirectToAction("AccessDenied", "Account");
            }
            // Construir y mostrar el modelo de vista del chat
            var vm = await BuildChatViewModelAsync(idActividad, sessionUserId.Value);
            return View(vm);
        }

        // =====================================
        // Acción: Enviar mensaje al chat (POST)
        // =====================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Chat(ChatViewModel model)
        {
            // Validar sesión de usuario
            var sessionUserId = HttpContext.Session.GetInt32("IdUsuario");
            if (sessionUserId == null)
            {
                return RedirectToAction("Index", "Home");
            }
            // Validar existencia de la actividad
            if (!await _mensajeDal.ActivityExistsAsync(model.IdActividad))
            {
                return NotFound();
            }
            // Validar acceso del usuario a la actividad
            if (!await _mensajeDal.UserHasAccessAsync(model.IdActividad, sessionUserId.Value))
            {
                return RedirectToAction("AccessDenied", "Account");
            }
            // Validar mensaje no vacío
            if (string.IsNullOrWhiteSpace(model.NewMessage))
            {
                ModelState.AddModelError(nameof(model.NewMessage), "Escribe un mensaje antes de enviarlo.");
            }
            // Si el modelo no es válido, recargar la vista con errores
            if (!ModelState.IsValid)
            {
                var invalidVm = await BuildChatViewModelAsync(model.IdActividad, sessionUserId.Value);
                invalidVm.NewMessage = model.NewMessage;
                return View(invalidVm);
            }
            // Limitar longitud del mensaje
            var trimmed = model.NewMessage!.Trim();
            if (trimmed.Length > 200)
            {
                trimmed = trimmed.Substring(0, 200);
            }
            // Crear y guardar el mensaje
            var message = new Mensaje
            {
                FkActividad = model.IdActividad,
                FkUsuario = sessionUserId.Value,
                FechaMensaje = DateTime.Now,
                Mensaje1 = trimmed
            };
            await _mensajeDal.AddMessageAsync(message);
            // Redirigir al chat actualizado
            return RedirectToAction(nameof(Chat), new { idActividad = model.IdActividad });
        }

        // ===============================================
        // Utilidad: Construir el modelo de vista del chat
        // ===============================================
        private async Task<ChatViewModel> BuildChatViewModelAsync(int idActividad, int currentUserId)
        {
            // Obtener mensajes, nombre de la actividad y si el usuario es anfitrión
            var messages = await _mensajeDal.GetMessagesAsync(idActividad);
            var activityName = await _mensajeDal.GetActivityNameAsync(idActividad) ?? "Actividad";
            var isHost = await _mensajeDal.IsHostAsync(idActividad, currentUserId);
            // Construir y devolver el modelo de vista
            return new ChatViewModel
            {
                IdActividad = idActividad,
                ActivityName = activityName,
                CurrentUserId = currentUserId,
                CurrentUserName = HttpContext.Session.GetString("UserName") ?? string.Empty,
                IsHost = isHost,
                Messages = messages.Select(m => new ChatMessageItem
                {
                    MessageId = m.IdMensaje,
                    UserId = m.FkUsuario,
                    UserName = m.FkUsuarioNavigation?.UserName ?? "Participante",
                    AvatarUrl = string.IsNullOrEmpty(m.FkUsuarioNavigation?.FotoPerfil) ? "/img/Rajesh.webp" : m.FkUsuarioNavigation.FotoPerfil,
                    SentAt = m.FechaMensaje,
                    Content = m.Mensaje1
                }).ToList()
            };
        }
    }
}
