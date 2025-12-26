/*
    DetalleActividadViewModel.cs
    ViewModel para mostrar el detalle de una actividad.
    Incluye la actividad, idioma, anfitrión y la lista de participantes.
*/

namespace ProyectoFinal.Models.ViewModels.ActividadViewModel
{
    public class DetalleActividadViewModel
    {
        // Entidad de la actividad
        public Actividad actividadVM { get; set; } = new Actividad();
        // Idioma asociado a la actividad
        public Idioma IdiomaVM { get; set; } = new Idioma();
        // Usuario anfitrión de la actividad
        public Usuario AnfitrionVM { get; set; } = new Usuario();
        // Lista de participantes en la actividad
        public List<ActividadUsuario> ParticipantesActividad { get; set; } = new List<ActividadUsuario>();
    }
}
