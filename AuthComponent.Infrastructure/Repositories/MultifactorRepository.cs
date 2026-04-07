using AuthComponent.Core.Interfaces.Repositories;
using AuthComponent.Infrastructure.Persistence;
using AuthComponent.Shared.Models.Catalogo;
using Microsoft.EntityFrameworkCore;

namespace AuthComponent.Infrastructure.Repositories
{
    internal class MultifactorRepository(AppDbContext _context) : IMultifactorRepository
    {
        public async Task<List<string>> GetEnablesTwoFactorsAsync()
        {
            return await _context.Cat_DobleFactor
                    .Where(cd => cd.Activo)
                    .Select(cd => cd.Clave)
                    .ToListAsync();
        }
    }
}
