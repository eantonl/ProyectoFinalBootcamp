/*
    CrearActividadViewModel.cs
    ViewModel para la creación de una nueva actividad.
    Incluye propiedades para los datos requeridos en el formulario de creación de actividades.
*/

using System.ComponentModel.DataAnnotations;

namespace ProyectoFinal.Models.ViewModels.ActividadViewModel
{
    public class CrearActividadViewModel
    {
        // Identificador del anfitrión de la actividad
        public int FkAnfitrion { get; set; }
        // Lista de intereses disponibles para seleccionar
        public List<Intere>? InteresesDisponibles { get; set; }
        // Identificador del interés seleccionado
        [Required(ErrorMessage = "Debes Elegir una Categoria")]
        public int FkInteres { get; set; }
        // Lista de idiomas disponibles para seleccionar
        public List<Idioma>? IdiomasDisponibles { get; set; }
        // Identificador del idioma seleccionado
        [Required(ErrorMessage = "Elegir un Idioma es obligatorio")]
        public int FkIdioma { get; set; }
        // Nombre de la actividad
        [Required(ErrorMessage = "Elegir un Nombre es obligatorio")]
        [StringLength(20)]
        [Display(Name = "Nombre de la Actividad")]
        public string NomActividad { get; set; } = "";
        // Descripción de la actividad
        [Required]
        [StringLength(2000)]
        [Display(Name = "Descripción de la Actividad")]
        public string Descripcion { get; set; } = "";
        // Duración en minutos
        [Required(ErrorMessage = "Añadir una Duración es obligatorio")]
        [Display(Name = "Duración en Minutos")]
        public int DuracionMins { get; set; }
        // Número máximo de participantes
        [Required(ErrorMessage = "Añadir un Número Máximo de Participantes es obligatorio")]
        [Display(Name = "Número máximo de participantes")]
        public int MaxParticipantes { get; set; }
        // Fecha de publicación de la actividad
        public DateTime FchPublicacion { get; set; }
        // Fecha de la actividad
        [Required(ErrorMessage = "Elegir una Fecha es obligatorio")]
        public DateOnly FchActividad { get; set; }
        // Ubicación de la actividad
        [Required(ErrorMessage = "Elegir una Ubicación es obligatorio")]
        [StringLength(120)]
        [Display(Name = "Ubicación de la Actividad")]
        public string Ubicacion { get; set; } = "";
        // URL de la imagen de la actividad
        [StringLength(200)]
        public string? ImagenActividadURL { get; set; }
        // Archivo de imagen de la actividad
        [Required(ErrorMessage = "La Imagen es obligatoria")]
        [Display(Name = "Imagen Actividad")]
        public IFormFile ImagenActividad { get; set; } = null!;
    }
}
