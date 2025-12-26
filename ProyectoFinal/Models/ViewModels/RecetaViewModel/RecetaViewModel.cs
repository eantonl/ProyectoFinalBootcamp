/*
    RecetaViewModel.cs
    ViewModel para mostrar la información de una receta en la vista.
    Incluye propiedades para los datos relevantes de la receta y su presentación.
*/

namespace ProyectoFinal.Models.ViewModels.RecetaViewModel
{
    public class RecetaViewModel
    {
        // Identificador único de la receta
        public int IdReceta { get; set; }
        // Nombre de la receta
        public string NomReceta { get; set; } = "";
        // Resumen de los ingredientes de la receta
        public string ResumenIngredientes { get; set; } = "";
        // Duración en minutos de la receta
        public int DuracionMinutos { get; set; }
        // Fecha de publicación en formato texto
        public string FechaTexto { get; set; } = "";
        // URL de la imagen de la receta
        public string ImagenUrl { get; set; } = "";
        // Nombre del autor de la receta
        public string AutorNombre { get; set; } = "";
        // País de origen de la receta
        public string PaisOrigen { get; set; } = "";
    }
}
