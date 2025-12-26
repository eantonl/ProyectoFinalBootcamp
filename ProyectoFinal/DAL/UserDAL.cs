/*
    UserDAL.cs
    Capa de acceso a datos para operaciones relacionadas con usuarios.
    Proporciona métodos para CRUD de usuarios, validaciones, gestión de intereses, idiomas y perfil completo.
*/

using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProyectoFinal.Models;
using ProyectoFinal.Models.ViewModels;

namespace ProyectoFinal.DAL
{
    public class UserDAL
    {
        // Contexto de base de datos y logger
        private readonly IntercambioCulturalContext _context;
        private readonly ILogger<UserDAL> _logger;

        // Constructor: inyección de contexto y logger
        public UserDAL(IntercambioCulturalContext context, ILogger<UserDAL> logger)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public UserDAL() { }

        // ======================================
        // Obtener participantes de una actividad
        // ======================================
        public List<Usuario> GetParticipantesActividad(int idActividad)
        {
            try
            {
                List<ActividadUsuario> AU = _context.ActividadUsuarios.Where(acu => acu.FkActividad == idActividad).ToList();
                List<Usuario> participantes = new List<Usuario>();
                foreach (var au in AU)
                {
                    participantes = _context.Usuarios.Where(u => u.IdUsuario == au.FkUsuario).ToList();
                }
                return participantes;
            }
            catch (Exception)
            {
                return null;
            }
        }

        // ==========================
        // Métodos básicos de usuario
        // ==========================
        public Task<Usuario?> GetUserByIdAsync(int idUsuario)
        {
            return _context.Usuarios.FirstOrDefaultAsync(u => u.IdUsuario == idUsuario);
        }

        public Task<Usuario?> GetUserByEmailAsync(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("El email no puede estar vacío.", nameof(email));
            return _context.Usuarios.FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<bool> UserNameExistsAsync(string userName)
        {
            if (string.IsNullOrWhiteSpace(userName))
                throw new ArgumentException("El nombre de usuario no puede estar vacío.", nameof(userName));
            try
            {
                var exists = await _context.Usuarios.AsNoTracking().AnyAsync(u => u.UserName == userName);
                _logger.LogInformation("Validación de existencia de UserName: {UserName}, Existe: {Exists}", userName, exists);
                return exists;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al verificar la existencia del UserName: {UserName}", userName);
                return false;
            }
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("El email no puede estar vacío.", nameof(email));
            var exists = await _context.Usuarios.AnyAsync(u => u.Email == email);
            _logger.LogInformation("Validación de existencia de Email: {Email}, Existe: {Exists}", email, exists);
            return exists;
        }

        public async Task CreateUserAsync(Usuario usuario)
        {
            if (usuario == null) throw new ArgumentNullException(nameof(usuario));
            try
            {
                _context.Usuarios.Add(usuario);
                await _context.SaveChangesAsync();
                _logger.LogInformation("Usuario creado exitosamente: {UserName}, Email: {Email}", usuario.UserName, usuario.Email);
            }
            catch (DbUpdateException dbEx) when (dbEx.InnerException is Microsoft.Data.SqlClient.SqlException sqlEx && sqlEx.Number == 2627)
            {
                var conflictField = sqlEx.Message.Contains("UserName") ? "UserName" : sqlEx.Message.Contains("Email") ? "Email" : "Unknown";
                _logger.LogError(dbEx, "Conflicto de clave única al crear usuario. Campo: {ConflictField}, Usuario: {UserName}, Email: {Email}", conflictField, usuario.UserName, usuario.Email);
                throw new InvalidOperationException($"El {conflictField} ya está registrado.", dbEx);
            }
            catch (DbUpdateException dbEx)
            {
                _logger.LogError(dbEx, "Error de BD al crear usuario. Usuario: {UserName}, Email: {Email}", usuario.UserName, usuario.Email);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error inesperado al crear usuario. Usuario: {UserName}, Email: {Email}", usuario.UserName, usuario.Email);
                throw;
            }
        }

        public async Task UpdateUserAsync(Usuario usuario)
        {
            if (usuario == null) throw new ArgumentNullException(nameof(usuario));
            try
            {
                _context.Usuarios.Update(usuario);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException dbEx)
            {
                _logger.LogError(dbEx, "Error de BD al actualizar usuario. Usuario ID: {Id}", usuario.IdUsuario);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error inesperado al actualizar usuario. Usuario ID: {Id}", usuario.IdUsuario);
                throw;
            }
        }

        public Task<bool> IsProfileCompleteAsync(int idUsuario)
        {
            return _context.Usuarios
                .Where(u => u.IdUsuario == idUsuario)
                .Select(u => (u.Email != null &&
                              u.FchNacim != null &&
                              u.FkPaisOrigen != null &&
                              u.FkPaisResidencia != null))
                .FirstOrDefaultAsync();
        }

        // ====================================================
        // Métodos adicionales para países, idiomas e intereses
        // ====================================================
        public async Task<List<SelectListItem>> GetCountriesAsync()
        {
            return await _context.Pais
                .Select(p => new SelectListItem { Value = p.IdPais.ToString(), Text = p.Pais })
                .ToListAsync();
        }

        public async Task<List<SelectListItem>> GetLanguagesAsync()
        {
            return await _context.Idiomas
                .Select(l => new SelectListItem { Value = l.IdIdioma.ToString(), Text = l.Idioma1 })
                .ToListAsync();
        }

        public async Task<int[]> GetUserLanguageIdsAsync(int userId)
        {
            return await _context.IdiomaUsuarios
                .Where(ui => ui.FkUsuario == userId)
                .Select(ui => ui.FkIdioma)
                .ToArrayAsync();
        }

        public async Task UpdateUserLanguagesAsync(int userId, int[] selectedLanguageIds)
        {
            var validLanguageIds = await _context.Idiomas.Select(i => i.IdIdioma).ToListAsync();
            var existing = _context.IdiomaUsuarios.Where(ui => ui.FkUsuario == userId);
            _context.IdiomaUsuarios.RemoveRange(existing);
            foreach (var idIdioma in selectedLanguageIds)
            {
                if (validLanguageIds.Contains(idIdioma))
                {
                    _context.IdiomaUsuarios.Add(new IdiomaUsuario
                    {
                        FkUsuario = userId,
                        FkIdioma = idIdioma
                    });
                }
            }
            await _context.SaveChangesAsync();
        }

        public async Task<PerfilUsuarioViewModel?> GetPerfilUsuarioAsync(int idUsuario, int? sessionUserId)
        {
            var user = await GetUserByIdAsync(idUsuario);
            if (user == null) return null;
            return new PerfilUsuarioViewModel
            {
                UserId = user.IdUsuario,
                UserName = user.UserName ?? string.Empty,
                Email = user.Email ?? string.Empty,
                Address = "",
                ProfileImageUrl = string.IsNullOrEmpty(user.FotoPerfil) ? "/img/Rajesh.webp" : user.FotoPerfil,
                IsOwner = sessionUserId == user.IdUsuario,
                Languages = await _context.IdiomaUsuarios
                    .Where(ui => ui.FkUsuario == idUsuario)
                    .Select(ui => ui.FkIdiomaNavigation.Idioma1)
                    .ToListAsync(),
                Interests = await _context.UsuarioInteres
                    .Where(ui => ui.FkUsuario == idUsuario)
                    .Select(ui => ui.FkInteresNavigation.NomInteres)
                    .ToListAsync(),
                Comments = await _context.Comentarios
                    .Where(c => c.FkUsuario == idUsuario)
                    .Select(c => new CommentViewModel
                    {
                        Id = c.IdComentario,
                        Text = c.Comentario1,
                        Likes = c.NumLikes ?? 0,
                        CreatedAt = DateTime.Now
                    })
                    .ToListAsync(),
                Activities = await _context.Actividads
                    .Where(a => a.FkAnfitrion == idUsuario)
                    .OrderByDescending(a => a.FchActividad)
                    .Select(a => new ActivityLinkViewModel
                    {
                        Id = a.IdActividad,
                        Title = a.NomActividad,
                        Date = a.FchActividad.ToDateTime(TimeOnly.MinValue)
                    })
                    .ToListAsync(),
                Recipes = await _context.Receta
                    .Where(r => r.FkAutorReceta == idUsuario)
                    .OrderByDescending(r => r.FechaPublicacion)
                    .Select(r => new RecipeLinkViewModel
                    {
                        Id = r.IdReceta,
                        Title = r.NomReceta,
                        PublishedAt = r.FechaPublicacion.ToDateTime(TimeOnly.MinValue)
                    })
                    .ToListAsync(),
                Badges = await _context.UsuarioMedallas
                    .Where(um => um.FkUsuario == idUsuario)
                    .Select(um => new BadgeViewModel
                    {
                        Name = um.FkMedallaNavigation.NombreMedalla,
                        Level = um.FkMedallaNavigation.NivelMedalla
                    })
                    .ToListAsync(),
                AboutMe = user.SobreMi ?? string.Empty,
            };
        }

        // ==========================================
        // Métodos para obtener y actualizar usuarios
        // ==========================================
        public Task<Usuario?> GetByIdAsync(int id)
        {
            return GetUserByIdAsync(id);
        }

        public List<Usuario> GetAllUsers()
        {
            try
            {
                return _context.Usuarios.ToList();
            }
            catch
            {
                return null;
            }
        }

        public void ActualizarContraseña(Usuario user, byte[] hash, byte[] salt)
        {
            try
            {
                user.PasswordSalt = salt;
                user.PasswordHash = hash;
                _context.Update(user);
                _context.SaveChanges();
            }
            catch
            {
            }
        }

        // ======================
        // Métodos para intereses
        // ======================
        public async Task<List<Intere>> GetAllInterestsAsync()
        {
            return await _context.Interes.ToListAsync();
        }

        public async Task<List<int>> GetUserInterestIdsAsync(int userId)
        {
            return await _context.UsuarioInteres
                .Where(ui => ui.FkUsuario == userId)
                .Select(ui => ui.FkInteres)
                .ToListAsync();
        }

        public async Task UpdateUserInterestsAsync(int userId, List<int> selectedInterestIds)
        {
            var existingInterests = _context.UsuarioInteres.Where(ui => ui.FkUsuario == userId);
            _context.UsuarioInteres.RemoveRange(existingInterests);
            foreach (var interestId in selectedInterestIds)
            {
                _context.UsuarioInteres.Add(new UsuarioIntere
                {
                    FkUsuario = userId,
                    FkInteres = interestId
                });
            }
            await _context.SaveChangesAsync();
        }
    }
}