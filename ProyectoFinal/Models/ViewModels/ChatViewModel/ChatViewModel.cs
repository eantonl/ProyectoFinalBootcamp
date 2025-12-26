/*
    ChatViewModel.cs
    ViewModel para la vista de chat grupal de actividades.
    Incluye propiedades para la actividad, mensajes, usuario actual y estado de anfitrión.
*/

using System.ComponentModel.DataAnnotations;

namespace ProyectoFinal.Models.ViewModels.ChatViewModel
{
    public class ChatViewModel
    {
        // Identificador de la actividad
        public int IdActividad { get; set; }
        // Nombre de la actividad
        public string ActivityName { get; set; } = string.Empty;
        // Lista de mensajes del chat
        public List<ChatMessageItem> Messages { get; set; } = new();
        // Mensaje nuevo a enviar
        [Display(Name = "Mensaje")]
        [StringLength(200, ErrorMessage = "El mensaje no puede superar los 200 caracteres.")]
        public string? NewMessage { get; set; }
        // Identificador del usuario actual
        public int CurrentUserId { get; set; }
        // Nombre del usuario actual
        public string CurrentUserName { get; set; } = string.Empty;
        // Indica si el usuario es anfitrión
        public bool IsHost { get; set; }
    }

    // Representa un mensaje individual en el chat
    public class ChatMessageItem
    {
        // Identificador del mensaje
        public int MessageId { get; set; }
        // Identificador del usuario que envió el mensaje
        public int UserId { get; set; }
        // Nombre del usuario que envió el mensaje
        public string UserName { get; set; } = string.Empty;
        // URL del avatar del usuario
        public string AvatarUrl { get; set; } = "/img/Rajesh.webp";
        // Fecha y hora de envío
        public DateTime SentAt { get; set; }
        // Contenido del mensaje
        public string Content { get; set; } = string.Empty;
    }
}
