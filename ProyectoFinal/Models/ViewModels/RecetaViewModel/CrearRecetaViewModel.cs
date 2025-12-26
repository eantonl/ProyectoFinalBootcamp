/*
    CrearRecetaViewModel.cs
    ViewModel para la creación de una nueva receta.
    Incluye propiedades para los datos requeridos en el formulario de creación de recetas.
*/

using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ProyectoFinal.Models.ViewModels.RecetaViewModel
{
    public class CrearRecetaViewModel
    {
        // Identificador del autor de la receta
        public int FkAutorReceta { get; set; }
        // Identificador del país de origen de la receta
        public int FkPaisOrigen { get; set; }
        // Nombre de la receta
        public string NomReceta { get; set; } = "";
        // Duración en minutos de la receta
        public int DuracionMinutos { get; set; }
        // Ingredientes de la receta
        public string Ingredientes { get; set; } = "";
        // Instrucciones de la receta
        public string InstruccionesReceta { get; set; } = "";
        // Archivo de imagen de la receta
        public IFormFile ImagenReceta { get; set; } = null!;
        // URL de la imagen de la receta (no validada)
        [ValidateNever]
        public string ImagenRecetaURL { get; set; } = "";
        // Fecha de publicación de la receta
        public DateTime FechaPublicacion { get; set; }
        // Lista de países disponibles para seleccionar (no validada)
        [ValidateNever]
        public List<SelectListItem> PaisesDisponibles { get; set; } = new List<SelectListItem>();
    }
}
