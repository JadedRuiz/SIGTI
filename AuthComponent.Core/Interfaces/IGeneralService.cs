using AuthComponent.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace AuthComponent.Core.Interfaces
{
    public interface IGeneralService
    {
        string GenerateHmac(string data, string secret);
        Task<GeneralResponse<ClaimsPrincipal>> ValidateToken(JwtSecurityTokenHandler Handler, string Token, byte[] Key);
        string CreateToken(JwtSecurityTokenHandler Handler, Claim[] Claims, byte[] Key, DateTime Expiration);
        Task RegSesionLog(Guid Nonce, string Accion, bool Exitoso, int? UsuarioSessionId, string? RazonFallo);
        Task<string?> GetConfigDb(string clave);
    }
}
