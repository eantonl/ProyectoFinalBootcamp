/*
    RecetaDAL.cs
    Capa de acceso a datos para la gestión de recetas.
    Proporciona métodos para obtener, insertar y validar recetas, así como obtener recetas por autor.
*/

using Microsoft.EntityFrameworkCore;
using ProyectoFinal.Models;

namespace ProyectoFinal.DAL
{
    public class RecetaDAL
    {
        // Contexto de base de datos
        private readonly IntercambioCulturalContext _context;

        // Constructor: inyección de contexto
        public RecetaDAL(IntercambioCulturalContext context)
        {
            _context = context;
        }

        // ========================================
        // Obtener todas las recetas con relaciones
        // ========================================
        public async Task<List<Recetum>> GetRecetasAsync()
        {
            return await _context.Receta
                .Include(r => r.FkAutorRecetaNavigation)
                .Include(r => r.FkPaisOrigenNavigation)
                .AsNoTracking()
                .OrderByDescending(r => r.FechaPublicacion)
                .ToListAsync();
        }

        // =========================
        // Obtener una receta por ID
        // =========================
        public async Task<Recetum?> GetRecetaByIdAsync(int id)
        {
            return await _context.Receta
                .Include(r => r.FkAutorRecetaNavigation)
                .Include(r => r.FkPaisOrigenNavigation)
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.IdReceta == id);
        }

        // ===============================
        // Obtener recetas por ID de autor
        // ===============================
        public async Task<IEnumerable<Recetum>> GetByAuthorIdAsync(int authorId)
        {
            return await _context.Receta
                .Where(r => r.FkAutorReceta == authorId)
                .OrderByDescending(r => r.FechaPublicacion)
                .ToListAsync();
        }

        // =========================
        // Insertar una nueva receta
        // =========================
        public async Task<bool> InsertarRecetaAsync(Recetum receta)
        {
            try
            {
                _context.Receta.Add(receta);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        // ================================================
        // Verificar si existe una receta por nombre y país
        // ================================================
        public bool RecetaExists(string nombreReceta, int paisOrigen)
        {
            try
            {
                return _context.Receta.Any(r =>
                    r.NomReceta == nombreReceta &&
                    r.FkPaisOrigen == paisOrigen
                );
            }
            catch (Exception ex)
            {
                // Manejo de error opcional
                return false;
            }
        }
    }
}
