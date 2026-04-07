using AuthComponent.Core.Interfaces.Repositories;
using AuthComponent.Infrastructure.Persistence;
using AuthComponent.Shared.Models.Log;

namespace AuthComponent.Infrastructure.Repositories
{
    internal class BitacoraRepository(AppDbContext _context) : IBitacoraRepository
    {
        public async Task SaveBitacoraAccessos(AccesosLog accesso)
        {
            await _context.AccesosLogs.AddAsync(accesso);
        }
    }
}