/*
    IdiomaDAL.cs
    Capa de acceso a datos para la gestión de idiomas y relaciones de usuario-idioma.
    Proporciona métodos para obtener, listar y actualizar idiomas asociados a usuarios.
*/

using Microsoft.EntityFrameworkCore;
using ProyectoFinal.Models;

namespace ProyectoFinal.DAL
{
    public class IdiomaDAL
    {
        // Contexto de base de datos y logger
        private readonly IntercambioCulturalContext _context;
        private readonly ILogger<IdiomaDAL> _logger;

        // Constructor: inyección de contexto y logger
        public IdiomaDAL(IntercambioCulturalContext context, ILogger<IdiomaDAL> logger)
        {
            _context = context;
            _logger = logger;
        }

        // =====================
        // Obtener idioma por ID
        // =====================
        public Task<Idioma>? GetIdiomaByID(int id)
        {
            try
            {
                return _context.Idiomas.FirstOrDefaultAsync(i => i.IdIdioma == id);
            }
            catch
            {
                return null;
            }
        }

        // =================================
        // Obtener todos los idiomas (lista)
        // =================================
        public List<Idioma> GetAllIdiomas()
        {
            try
            {
                List<Idioma> idiomas = new List<Idioma>();
                idiomas = _context.Idiomas.ToList();
                return idiomas;
            }
            catch
            {
                return null;
            }
        }

        // =================================
        // Obtener todos los idiomas (async)
        // =================================
        public Task<List<Idioma>> GetAllAsync()
        {
            return _context.Idiomas.OrderBy(i => i.Idioma1).ToListAsync();
        }

        // ====================================
        // Obtener IDs de idiomas de un usuario
        // ====================================
        public Task<int[]> GetUserLanguageIdsAsync(int userId)
        {
            return _context.IdiomaUsuarios
                .Where(iu => iu.FkUsuario == userId)
                .OrderBy(iu => iu.IdIdiomaUsuario)
                .Select(iu => iu.FkIdioma)
                .ToArrayAsync();
        }

        // ================================
        // Reemplazar idiomas de un usuario
        // ================================
        public async Task ReplaceUserLanguagesAsync(int userId, int[] languageIds)
        {
            // Elimina los idiomas existentes
            var existing = await _context.IdiomaUsuarios.Where(iu => iu.FkUsuario == userId).ToListAsync();
            _context.IdiomaUsuarios.RemoveRange(existing);
            // Agrega los nuevos idiomas
            foreach (var id in languageIds)
            {
                _context.IdiomaUsuarios.Add(new IdiomaUsuario { FkUsuario = userId, FkIdioma = id });
            }
            await _context.SaveChangesAsync();
        }
    }
}
