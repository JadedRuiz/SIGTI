using AuthComponent.Shared.DTOs;
using AuthComponent.Shared.Models;

namespace AuthComponent.Core.Interfaces.Services
{
    public interface IPlataformaService
    {
        public Task<GeneralResponse<PagedResult<PlataformasDto>>> GetPlataformasAsync(PlataformasRequest request);
        public Task<GeneralResponse<string>> NuevaPlataformaAsync(NuevaPlataformaRequest request);
    }
}
