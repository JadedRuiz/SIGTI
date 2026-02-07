using AuthComponent.Shared.DTOs;
using System.Threading.Tasks;

namespace AuthComponent.Admin.Core.Interfaces
{
    public interface IPlataformaService
    {
        public Task<PagedResult<PlataformasDto?>> GetPlataformasAsync(PlataformasRequest request);
    }
}
