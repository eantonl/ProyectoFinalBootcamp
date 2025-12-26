/*
    MensajeDAL.cs
    Capa de acceso a datos para la gestión de mensajes en actividades (chat grupal).
    Proporciona métodos para verificar acceso, obtener mensajes y agregar mensajes a una actividad.
*/

using Microsoft.EntityFrameworkCore;
using ProyectoFinal.Models;

namespace ProyectoFinal.DAL
{
    public class MensajeDAL
    {
        // Contexto de base de datos
        private readonly IntercambioCulturalContext _context;

        // Constructor: inyección de contexto
        public MensajeDAL(IntercambioCulturalContext context)
        {
            _context = context;
        }

        // ================================
        // Verificar si existe la actividad
        // ================================
        public async Task<bool> ActivityExistsAsync(int idActividad)
        {
            return await _context.Actividads.AnyAsync(a => a.IdActividad == idActividad);
        }

        // =================================
        // Obtener el nombre de la actividad
        // =================================
        public async Task<string?> GetActivityNameAsync(int idActividad)
        {
            return await _context.Actividads
                .Where(a => a.IdActividad == idActividad)
                .Select(a => a.NomActividad)
                .FirstOrDefaultAsync();
        }

        // ==============================================================================
        // Verificar si el usuario tiene acceso a la actividad (anfitrión o participante)
        // ==============================================================================
        public async Task<bool> UserHasAccessAsync(int idActividad, int idUsuario)
        {
            var isHost = await _context.Actividads
                .AnyAsync(a => a.IdActividad == idActividad && a.FkAnfitrion == idUsuario);
            if (isHost)
            {
                return true;
            }
            var isParticipant = await _context.ActividadUsuarios
                .AnyAsync(au => au.FkActividad == idActividad && au.FkUsuario == idUsuario);
            return isParticipant;
        }

        // ====================================================
        // Verificar si el usuario es anfitrión de la actividad
        // ====================================================
        public async Task<bool> IsHostAsync(int idActividad, int idUsuario)
        {
            return await _context.Actividads
                .AnyAsync(a => a.IdActividad == idActividad && a.FkAnfitrion == idUsuario);
        }

        // =================================
        // Obtener mensajes de una actividad
        // =================================
        public async Task<List<Mensaje>> GetMessagesAsync(int idActividad)
        {
            return await _context.Mensajes
                .Where(m => m.FkActividad == idActividad)
                .Include(m => m.FkUsuarioNavigation)
                .OrderBy(m => m.FechaMensaje)
                .ToListAsync();
        }

        // ==================================
        // Agregar un mensaje a una actividad
        // ==================================
        public async Task AddMessageAsync(Mensaje mensaje)
        {
            _context.Mensajes.Add(mensaje);
            await _context.SaveChangesAsync();
        }
    }
}
