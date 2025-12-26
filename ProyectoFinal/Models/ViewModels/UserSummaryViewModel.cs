/*
    UserSummaryViewModel.cs
    ViewModel para representar un resumen del usuario en las vistas.
    Incluye identificador, nombre de usuario y correo electrónico.
*/

namespace ProyectoFinal.Models.ViewModels
{
    public class UserSummaryViewModel
    {
        // Identificador único del usuario
        public int IdUsuario { get; set; }
        // Nombre de usuario (puede ser null si no está definido)
        public string? UserName { get; set; }
        // Email del usuario (puede ser null si no está definido)
        public string? Email { get; set; }
    }
}