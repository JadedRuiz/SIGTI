using AuthComponent.Core.Interfaces.Repositories;
using AuthComponent.Infrastructure.Persistence;
using AuthComponent.Shared.Models.Informacion;
using Azure.Core;
using Microsoft.EntityFrameworkCore;

namespace AuthComponent.Infrastructure.Repositories
{
    internal class PlataformaRepository(AppDbContext _context) : IPlataformasRepository
    {
        public async Task<Plataformas?> GetPlataformByAppKey(string AppKey)
        {
            return await _context.Plataformas.FirstOrDefaultAsync(p => p.AppKey == AppKey);
        }

        public async Task<Plataformas?> GetPlataformIncludePlatformAuthByAppKey(string AppKey)
        {
            return await _context.Plataformas
                .Include(p => p.PlataformasAuth)
                    .ThenInclude(r => r.PlataformaAuth)
                .FirstOrDefaultAsync(p => p.AppKey == AppKey);
        }

        public async Task<bool> ValidatePermisosByPlataformAuthIdAsync(int PlataformaAuthId, string AppKey)
        {
            return await _context.Plataformas
                .AsNoTracking()
                .AnyAsync(p => p.AppKey == AppKey &&
                               p.PlataformasAuth!.Any(r => r.PlataformaAuthId == PlataformaAuthId && r.Activa));
        }
    }
}
