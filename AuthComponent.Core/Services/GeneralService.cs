using AuthComponent.Core.Data;
using AuthComponent.Core.Interfaces;
using AuthComponent.Shared.Constants;
using AuthComponent.Shared.DTOs;
using AuthComponent.Shared.Models.Log;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace AuthComponent.Core.Services
{
    public class GeneralService (
        AppDbContext _context
    ) : IGeneralService
    {
        public string GenerateHmac(string data, string secret)
        {
            var key = Encoding.UTF8.GetBytes(secret);
            using var hmac = new HMACSHA256(key);
            var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(data));
            return Base64UrlEncode(hash);
        }

        public async Task<GeneralResponse<ClaimsPrincipal>> ValidateToken(JwtSecurityTokenHandler Handler, string Token, byte[] Key)
        {
            if (!Handler.CanReadToken(Token))
                return GeneralResponse<ClaimsPrincipal>.Failure(DiccionarioMensajes.GE.NoAutorizado);

            var parameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = "AuthComponent",
                ValidateAudience = true,
                ValidAudience = "YucatanGob",
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Key),
                ClockSkew = TimeSpan.Zero
            };

            SecurityToken validatedToken;
            ClaimsPrincipal principal;

            try
            {
                principal = Handler.ValidateToken(Token, parameters, out validatedToken);
            }
            catch
            {
                return GeneralResponse<ClaimsPrincipal>.Failure(DiccionarioMensajes.GE.NoAutorizado);
            }

            return GeneralResponse<ClaimsPrincipal>.Ok(principal);
        }

        public string CreateToken(JwtSecurityTokenHandler Handler, Claim[] Claims, byte[] Key, DateTime Expiration)
        {
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(Claims),
                Expires = Expiration,
                Issuer = "AuthComponent",
                Audience = "YucatanGob",
                SigningCredentials = new SigningCredentials(
                        new SymmetricSecurityKey(Key),
                        SecurityAlgorithms.HmacSha256Signature)
            };

            return Handler.WriteToken(Handler.CreateToken(tokenDescriptor));
        }

        public async Task RegSesionLog(Guid Nonce, string Accion, bool Exitoso, int? UsuarioSessionId, string? RazonFallo)
        {
            var newSessionLog = new SessionLog
            {
                UsuarioSesionId = UsuarioSessionId,
                Accion = Accion,
                Exitoso = Exitoso,
                RazonFallo = RazonFallo,
                Nonce = Nonce,
                CreadoEn = DateTime.Now
            };

            await _context.SessionLogs.AddAsync(newSessionLog);
            await _context.SaveChangesAsync();
        }

        public async Task<string?> GetConfigDb(string clave)
        {
            var valor = await _context.Configuraciones
                .Where(x => x.Clave == clave)
                .Select(x => x.Valor)
                .FirstOrDefaultAsync();

            return valor ?? null;
        }

        #region [Métodos privados]
        private string Base64UrlEncode(byte[] input)
        {
            return Convert.ToBase64String(input)
                .Replace("+", "-")
                .Replace("/", "_")
                .Replace("=", "");
        }
        #endregion
    }
}
