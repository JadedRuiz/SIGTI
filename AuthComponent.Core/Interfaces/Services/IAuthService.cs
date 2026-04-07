using AuthComponent.Shared.DTOs;

namespace AuthComponent.Core.Interfaces.Services
{
    public interface IAuthService
    {
        Task<GeneralResponse<LoginDto>> LoginAsync(LoginRequest resquest);
        Task<bool> ValidarPermisosAsync(string appKey, int platAuthId);
    }
}
