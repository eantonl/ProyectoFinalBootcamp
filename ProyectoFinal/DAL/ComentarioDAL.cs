/*
    ComentarioDAL.cs
    Capa de acceso a datos para la gestión de comentarios.
    Proporciona métodos para obtener comentarios por usuario.
*/

// ** PENDIENTE DE IMPLEMENTACIÓN ** //

using Microsoft.EntityFrameworkCore;
using ProyectoFinal.Models;

namespace ProyectoFinal.DAL
{
    public class ComentarioDAL
    {
        // Contexto de base de datos
        private readonly IntercambioCulturalContext _context;

        // Constructor: inyección de contexto
        public ComentarioDAL(IntercambioCulturalContext context)
        {
            _context = context;
        }

        // =====================================
        // Obtener comentarios por ID de usuario
        // =====================================
        public async Task<IEnumerable<Comentario>> GetByUserIdAsync(int userId)
        {
            var query = _context.Comentarios
                .Where(c => c.FkUsuario == userId);
            return await query.ToListAsync();
        }
    }
}
