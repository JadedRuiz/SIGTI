using AuthComponent.Core.Interfaces.Services;
using AuthComponent.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AuthComponent.Infrastructure.ExternalServices
{
    internal class ConfigService(AppDbContext _context) : IConfigService
    {
        public async Task<string?> GetConfigAsync(string clave)
        {
            return await _context.Configuraciones
                .Where(x => x.Clave == clave)
                .Select(x => x.Valor)
                .FirstOrDefaultAsync();
        }
    }
}