using AuthComponent.Shared.DTOs;
using System.Threading.Tasks;

namespace AuthComponent.Admin.Core.Interfaces
{
    public interface IAuthService
    {
        Task<(bool Success, string Message)> LoginAsync(LoginRequest credenciales);
    }
}
