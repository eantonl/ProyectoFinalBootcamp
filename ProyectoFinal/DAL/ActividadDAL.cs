/*
    ActividadDAL.cs
    Capa de acceso a datos para la gestión de actividades.
    Proporciona métodos para obtener, insertar, validar y gestionar actividades y sus participantes.
*/

using Microsoft.EntityFrameworkCore;
using ProyectoFinal.Models;

namespace ProyectoFinal.DAL
{
    public class ActividadDAL
    {
        // Contexto de base de datos
        private readonly IntercambioCulturalContext _context;

        // Constructor: inyección de contexto
        public ActividadDAL(IntercambioCulturalContext context)
        {
            _context = context;
        }

        // =============================================
        // Obtener una actividad por ID (sin relaciones)
        // =============================================
        public Task<Actividad?> GetActividadByID(int idActividad)
        {
            return _context.Actividads.FirstOrDefaultAsync(a => a.IdActividad == idActividad);
        }

        // ========================================================
        // Verificar si una actividad existe por ID, nombre y fecha
        // ========================================================
        public bool ActividadExists(int id, string nombreActividad, DateOnly fechaActividad)
        {
            try
            {
                if (_context.Actividads.Any(a => a.IdActividad == id || (a.NomActividad == nombreActividad && a.FchActividad == fechaActividad)))
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }

        // ============================
        // Insertar una nueva actividad
        // ============================
        public bool InsertarActividad(Actividad actividad)
        {
            try
            {
                _context.Actividads.Add(actividad);
                _context.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        // =======================================
        // Obtener actividades por ID de anfitrión
        // =======================================
        public async Task<IEnumerable<Actividad>> GetByHostIdAsync(int hostId)
        {
            var query = _context.Actividads
                .Where(a => a.FkAnfitrion == hostId);
            return await query.ToListAsync();
        }

        // ============================================
        // Obtener todas las actividades con relaciones
        // ============================================
        public async Task<List<Actividad>> GetActividadesAsync()
        {
            return await _context.Actividads
                .Include(a => a.FkAnfitrionNavigation)
                .Include(a => a.FkIdiomaNavigation)
                .Include(a => a.ActividadUsuarios)
                .AsNoTracking()
                .OrderByDescending(a => a.FchPublicacion)
                .ToListAsync();
        }

        // =============================================
        // Obtener una actividad por ID (con relaciones)
        // =============================================
        public async Task<Actividad?> GetActividadByIdAsync(int id)
        {
            return await _context.Actividads
                .Include(a => a.FkAnfitrionNavigation)
                .Include(a => a.FkIdiomaNavigation)
                .Include(a => a.ActividadUsuarios)
                .FirstOrDefaultAsync(a => a.IdActividad == id);
        }

        // ==========================
        // Obtener lista de intereses
        // ==========================
        public List<Intere> GetInteresesToAList()
        {
            try
            {
                List<Intere> intereses = _context.Interes.ToList();
                return intereses;
            }
            catch (Exception)
            {
                return new List<Intere>();
            }
        }

        // ======================================
        // Obtener participantes de una actividad
        // ======================================
        public List<ActividadUsuario> GetParticipantesInActividad(int IdActividad)
        {
            try
            {
                List<ActividadUsuario> participantes = _context.ActividadUsuarios
                                                       .Where(aFk => aFk.FkActividad == IdActividad).ToList();
                return participantes;
            }
            catch (Exception)
            {
                return new List<ActividadUsuario>();
            }
        }

        // ============================
        // Unir usuario a una actividad
        // ============================
        public bool UnirUsuarioActividad(int idActividad, int idUsuario)
        {
            try
            {
                var actividadUsuario = new ActividadUsuario
                {
                    FkActividad = idActividad,
                    FkUsuario = idUsuario
                };
                _context.ActividadUsuarios.Add(actividadUsuario);
                _context.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
