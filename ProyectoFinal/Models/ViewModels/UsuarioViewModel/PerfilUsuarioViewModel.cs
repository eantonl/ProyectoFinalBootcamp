/*
    PerfilUsuarioViewModel.cs
    ViewModel para mostrar el perfil de usuario.
    Incluye datos personales, listas de intereses, idiomas, actividades, recetas, comentarios y badges.
*/

namespace ProyectoFinal.Models.ViewModels
{
    public class PerfilUsuarioViewModel
    {
        // Identificador del usuario
        public int UserId { get; set; }
        // Nombre de usuario
        public string UserName { get; set; } = string.Empty;
        // Imagen de perfil (o Rajesh.webp si no hay)
        public string ProfileImageUrl { get; set; } = string.Empty;
        // Nombre real del usuario (opcional)
        public string FirstName { get; set; } = string.Empty;
        // Apellido real del usuario (opcional)
        public string LastName { get; set; } = string.Empty;
        // Correo electrónico
        public string Email { get; set; } = string.Empty;
        // Dirección del usuario (opcional)
        public string Address { get; set; } = string.Empty;
        // Sobre mí (biografía)
        public string AboutMe { get; set; } = string.Empty;
        // Indica si el perfil pertenece al usuario autenticado
        public bool IsOwner { get; set; }
        // Lista de idiomas del usuario
        public List<string> Languages { get; set; } = new();
        // Lista de intereses del usuario
        public List<string> Interests { get; set; } = new();
        // Comentarios realizados por el usuario
        public List<CommentViewModel> Comments { get; set; } = new();
        // Actividades creadas por el usuario
        public List<ActivityLinkViewModel> Activities { get; set; } = new();
        // Recetas creadas por el usuario
        public List<RecipeLinkViewModel> Recipes { get; set; } = new();
        // Insignias obtenidas por el usuario
        public List<BadgeViewModel> Badges { get; set; } = new();
    }

    // ViewModel para comentarios
    public class CommentViewModel
    {
        public int Id { get; set; }
        public string Text { get; set; } = string.Empty;
        public int Likes { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    // ViewModel para enlaces a actividades
    public class ActivityLinkViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public DateTime Date { get; set; }
    }

    // ViewModel para enlaces a recetas
    public class RecipeLinkViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public DateTime PublishedAt { get; set; }
    }

    // ViewModel para insignias
    public class BadgeViewModel
    {
        public string Name { get; set; } = string.Empty;
        public int Level { get; set; }
    }
}