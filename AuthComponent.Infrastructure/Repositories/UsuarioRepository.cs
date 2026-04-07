using AuthComponent.Core.Interfaces.Repositories;
using AuthComponent.Infrastructure.Persistence;
using AuthComponent.Shared.Models.Seguridad;
using Azure.Core;
using Microsoft.EntityFrameworkCore;

namespace AuthComponent.Infrastructure.Repositories
{
    internal class UsuarioRepository(AppDbContext _context) : IUsuarioRepository
    {
        public async Task<Usuarios?> GetUserByEmailAsync(string Email)
        {
            return await _context.Usuarios.FirstOrDefaultAsync(us => us.Correo == Email);
        }

        public async Task<Usuarios?> GetUserByUsernameAsync(string Username)
        {
            return await _context.Usuarios.FirstOrDefaultAsync(u => u.Usuario == Username);
        }

        public async Task<UsuarioSesion?> GetSesionUserMultifactorByNonce(Guid Nonce)
        {
            return await _context.UsuarioSesion
                .FirstOrDefaultAsync(s => s.Nonce == Nonce && s.Tipo == "multifactor");
        }

        public async Task<UsuarioSesion?> GetSesionUserIncludesByNoceAsync(Guid Nonce)
        {
            return await _context.UsuarioSesion
                    .Include(us => us.Plataforma)
                    .Include(us => us.Usuario)
                        .ThenInclude(u => u.DobleFactores)
                            .ThenInclude(df => df.TipoDobleFactor)
                    .FirstOrDefaultAsync(us => us.Nonce == Nonce);
        }

        public async Task<UsuarioSesion?> GetSesionUserIncludeUserByNoceAsync(Guid Nonce)
        {
            return await _context.UsuarioSesion
                    .Include(us => us.Usuario)
                        .ThenInclude(u => u.DobleFactores)
                            .ThenInclude(df => df.TipoDobleFactor)
                    .FirstOrDefaultAsync(us => us.Nonce == Nonce);
        }

        public async Task<UsuarioSesion?> ExisteUsuarioSesionAsync(string Email, int PlataformaId)
        {
            return await _context.UsuarioSesion
                .FirstOrDefaultAsync(us => us.Usuario.Correo == Email && us.PlataformaId == PlataformaId && us.Activo);
        }

        public async Task AddSesionUserAsync(UsuarioSesion UsuarioSesion)
        {
            await _context.UsuarioSesion.AddAsync(UsuarioSesion);
        }

        public async Task AddUserAsync(Usuarios user)
        {
            await _context.Usuarios.AddAsync(user);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
