using AuthComponent.Shared.DTOs;
using AuthComponent.Shared.Models.Seguridad;
using System.Security.Claims;

namespace AuthComponent.Core.Interfaces.Services
{
    public interface ITokenService
    {
        string GenerateSesionToken(Usuarios Usuario, byte[] key);
        string GenerateToken(IEnumerable<Claim> claims, DateTime expires, byte[] key);
        Task<GeneralResponse<ClaimsPrincipal>> ValidateToken(string token, byte[] key);
        bool CanReadToken(string token);
    }
}
