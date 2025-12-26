/*
    ActividadViewModel.cs
    ViewModel para representar la información de una actividad en la vista.
    Incluye propiedades para mostrar datos relevantes de la actividad y el estado de participación del usuario.
*/

namespace ProyectoFinal.Models.ViewModels.ActividadViewModel
{
    public class ActividadViewModel
    {
        // Identificador único de la actividad
        public int IdActividad { get; set; }
        // Nombre de la actividad
        public string NomActividad { get; set; } = "";
        // Resumen o descripción corta de la actividad
        public string Resumen { get; set; } = "";
        // Fecha de la actividad en formato texto
        public string FechaTexto { get; set; } = "";
        // Ubicación de la actividad
        public string Ubicacion { get; set; } = "";
        // URL de la imagen asociada a la actividad
        public string ImagenUrl { get; set; } = "";
        // Nombre del anfitrión de la actividad
        public string AnfitrionNombre { get; set; } = "";
        // Nombre del idioma de la actividad
        public string IdiomaNombre { get; set; } = "";
        // Número de participantes
        public int ParticipantsCount { get; set; }
        // Indica si el usuario actual está unido a la actividad
        public bool IsUserJoined { get; set; }
    }
}
