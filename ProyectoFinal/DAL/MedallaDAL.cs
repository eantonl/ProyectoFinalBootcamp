/*
    MedallaDAL.cs
    Capa de acceso a datos para la gestión de medallas de usuario.
    Proporciona métodos para obtener las medallas asociadas a un usuario.
*/

// ** PENDIENTE DE IMPLEMENTACIÓN ** //

using Microsoft.EntityFrameworkCore;
using ProyectoFinal.Models;

namespace ProyectoFinal.DAL
{
    public class MedallaDAL
    {
        // Contexto de base de datos
        private readonly IntercambioCulturalContext _context;

        // Constructor: inyección de contexto
        public MedallaDAL(IntercambioCulturalContext context)
        {
            _context = context;
        }

        // ==================================
        // Obtener medallas por ID de usuario
        // ==================================
        public async Task<IEnumerable<Medalla>> GetByUserIdAsync(int userId)
        {
            var query = from um in _context.UsuarioMedallas
                        where um.FkUsuario == userId
                        join m in _context.Medallas on um.FkMedalla equals m.IdMedalla
                        select m;
            return await query.ToListAsync();
        }
    }
}
