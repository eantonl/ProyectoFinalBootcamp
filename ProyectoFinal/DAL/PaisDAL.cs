/*
    PaisDAL.cs
    Capa de acceso a datos para la gestión de países.
    Proporciona métodos para obtener la lista de países ordenados alfabéticamente.
*/

using Microsoft.EntityFrameworkCore;
using ProyectoFinal.Models;

namespace ProyectoFinal.DAL
{
    public class PaisDAL
    {
        // Contexto de base de datos y logger
        private readonly IntercambioCulturalContext _context;
        private readonly ILogger<PaisDAL> _logger;

        // Constructor: inyección de contexto y logger
        public PaisDAL(IntercambioCulturalContext context, ILogger<PaisDAL> logger)
        {
            _context = context;
            _logger = logger;
        }

        // ==================================================
        // Obtener todos los países ordenados alfabéticamente
        // ==================================================
        public Task<List<Pai>> GetAllAsync()
        {
            return _context.Pais.OrderBy(p => p.Pais).ToListAsync();
        }
    }
}
