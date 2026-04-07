using AuthComponent.Core.Interfaces.Repositories;
using AuthComponent.Infrastructure.Persistence;
using AuthComponent.Shared.DTOs;
using AuthComponent.Shared.Models.Log;
using AuthComponent.Shared.Models.Relacion;
using AuthComponent.Shared.Models.Seguridad;
using Microsoft.EntityFrameworkCore;

namespace AuthComponent.Infrastructure.Repositories
{
    internal class AccesoRepository(AppDbContext _context) : IAccesoRepository
    {
        public async Task<int> GetCachedAccessSessionsAsync(int accesoId)
        {
            return await _context.Sesiones
                .CountAsync(s => s.AccesoId == accesoId && s.Expira > DateTime.UtcNow);
        }

        public async Task<Accesos?> GetByPublicIdAsync(Guid publicId)
        {
            return await _context.Accesos
                .FirstOrDefaultAsync(a => a.PublicId == publicId && a.Activo);
        }

        public async Task<Accesos?> GetByPublicIdStringAsync(string publicId)
        {
            return await _context.Accesos
                .FirstOrDefaultAsync(a => a.PublicId.ToString() == publicId && a.Activo);
        }

        public async Task<Sesiones?> GetSesionActivaAsync(int accesoId, string fingerprint)
        {
            return await _context.Sesiones
                .FirstOrDefaultAsync(s =>
                    s.AccesoId == accesoId &&
                    s.Fingerprint == fingerprint &&
                    s.Expira > DateTime.UtcNow);
        }

        public async Task<Sesiones?> GetSesionConAccesoAsync(int sesionId, int accesoId, string nonce)
        {
            return await _context.Sesiones
                .Include(s => s.Acceso)
                .FirstOrDefaultAsync(s =>
                    s.Id == sesionId &&
                    s.AccesoId == accesoId &&
                    s.Nonce == nonce);
        }

        public async Task<List<PermisosResponse>> GetPermisosAsync(int accesoId)
        {
            return await _context.AccesoComponentes
                .Include(ac => ac.Componente)
                .Where(ac => ac.AccesoId == accesoId)
                .Select(ac => new PermisosResponse(ac.Componente.Clave, ac.PermisoRead, ac.PermisoWrite, ac.PermisoAdmin))
                .ToListAsync();
        }

        public async Task<AccesoComponente?> GetPermisoAsync(int accesoId, string widgetClave)
        {
            return await _context.AccesoComponentes
                .Include(ac => ac.Componente)
                .FirstOrDefaultAsync(ac =>
                    ac.AccesoId == accesoId &&
                    ac.Componente.Clave == widgetClave);
        }

        public async Task<bool> TienePermisoAsync(int accesoId, string widgetClave)
        {
            return await _context.AccesoComponentes
                .AnyAsync(ac =>
                    ac.AccesoId == accesoId &&
                    ac.Componente.Clave == widgetClave &&
                    (ac.PermisoRead || ac.PermisoAdmin));
        }

        public async Task AddSesionAsync(Sesiones sesion)
        {
            await _context.Sesiones.AddAsync(sesion);
        }

        public Task UpdateSesionAsync(Sesiones sesion)
        {
            _context.Sesiones.Update(sesion);
            return Task.CompletedTask;
        }

        public async Task SaveAccessAsync(Accesos acceso)
        {
            await _context.Accesos.AddAsync(acceso);
        }

        public async Task SaveAccesoComponentesAsync(List<AccesoComponente> permisos)
        {
            await _context.AccesoComponentes.AddRangeAsync(permisos);
        }

        public async Task SaveLogAsync(AccesosLog log)
        {
            await _context.AccesosLogs.AddAsync(log);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}