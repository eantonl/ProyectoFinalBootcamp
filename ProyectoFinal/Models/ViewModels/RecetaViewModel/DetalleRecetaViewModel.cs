/*
    DetalleRecetaViewModel.cs
    ViewModel para mostrar el detalle de una receta.
    Incluye propiedades para los datos relevantes de la receta y su presentación en la vista de detalle.
*/

namespace ProyectoFinal.Models.ViewModels.RecetaViewModel
{
    public class DetalleRecetaViewModel
    {
        // Identificador único de la receta
        public int IdReceta { get; set; }
        // Nombre de la receta
        public string NomReceta { get; set; } = "";
        // Resumen de los ingredientes de la receta
        public string ResumenIngredientes { get; set; } = "";
        // Instrucciones de la receta
        public string Instrucciones { get; set; } = "";
        // Duración en minutos de la receta
        public int DuracionMinutos { get; set; }
        // Fecha de publicación en formato texto
        public string FechaTexto { get; set; } = "";
        // URL de la imagen de la receta
        public string ImagenUrl { get; set; } = "";
        // Nombre del autor de la receta
        public string AutorNombre { get; set; } = "";
        // URL de la imagen del autor
        public string AutorImagenUrl { get; set; } = "";
        // País de origen de la receta
        public string PaisOrigen { get; set; } = "";
    }
}
