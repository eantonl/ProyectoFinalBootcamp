/*
    ModificarPerfilViewModel.cs
    ViewModel para la modificación del perfil de usuario.
    Incluye datos personales, imagen de perfil, países, idiomas e intereses seleccionados.
*/

using Microsoft.AspNetCore.Mvc.Rendering;

namespace ProyectoFinal.Models.ViewModels
{
    public class ModificarPerfilViewModel
    {
        // Identificador del usuario
        public int IdUsuario { get; set; }
        // Nombre de usuario
        public string UserName { get; set; } = string.Empty;
        // Correo electrónico
        public string? Email { get; set; }
        // Fecha de nacimiento
        public DateTime? FchNacim { get; set; }
        // Identificador del país de origen
        public int? FkPaisOrigen { get; set; }
        // Identificador del país de residencia
        public int? FkPaisResidencia { get; set; }
        // Texto "Sobre mí"
        public string? SobreMi { get; set; }
        // URL de la imagen de perfil actual
        public string? ProfileImageUrl { get; set; }
        // Archivo de imagen subido desde el formulario
        public IFormFile? ProfileImageFile { get; set; }
        // Indica si el usuario solo está visitando el perfil
        public bool JustVisiting { get; set; }
        // Lista de países disponibles
        public List<SelectListItem> Countries { get; set; } = new();
        // Lista de idiomas disponibles
        public List<SelectListItem> Languages { get; set; } = new();
        // Identificadores de los idiomas seleccionados
        public int[] SelectedLanguageIds { get; set; } = Array.Empty<int>();
        // Lista de intereses disponibles
        public List<Intere> Intereses { get; set; } = new();
        // Identificadores de los intereses seleccionados
        public List<int> SelectedInteresIds { get; set; } = new();
    }
}