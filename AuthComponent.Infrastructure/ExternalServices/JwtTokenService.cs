using AuthComponent.Core.Interfaces.Services;
using AuthComponent.Shared.Constants;
using AuthComponent.Shared.DTOs;
using AuthComponent.Shared.Models.Seguridad;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

internal class JwtTokenService : ITokenService
{

    public bool CanReadToken(string token)
    {
        var handler = new JwtSecurityTokenHandler();

        return handler.CanReadToken(token);
    }

    public string GenerateSesionToken(Usuarios Usuario, byte[] key)
    {
        var securityKey = new SymmetricSecurityKey(key);
        var crendentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
                new Claim(ClaimTypes.NameIdentifier, Usuario.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, Usuario.Correo),
                new Claim("Nombre", $"{Usuario.Nombres} {Usuario.ApellidoPaterno}")
            };

        // Creamos el token
        var token = new JwtSecurityToken(
            issuer: "AuthComponent",
            audience: "YucatanGob",
            claims: claims,
            expires: DateTime.UtcNow.AddHours(2),
            signingCredentials: crendentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public string GenerateToken(IEnumerable<Claim> claims, DateTime expires, byte[] key)
    {
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = expires,
            Issuer = "AuthComponent",
            Audience = "YucatanGob",
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(key),
                SecurityAlgorithms.HmacSha256Signature)
        };

        var handler = new JwtSecurityTokenHandler();
        return handler.WriteToken(handler.CreateToken(tokenDescriptor));
    }

    public async Task<GeneralResponse<ClaimsPrincipal>> ValidateToken(string token, byte[] key)
    {
        var handler = new JwtSecurityTokenHandler();

        if (!handler.CanReadToken(token))
            return GeneralResponse<ClaimsPrincipal>.Failure(DiccionarioMensajes.GE.NoAutorizado);

        var parameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = "AuthComponent",
            ValidateAudience = true,
            ValidAudience = "YucatanGob",
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(key),
            ClockSkew = TimeSpan.Zero
        };

        SecurityToken validatedToken;
        ClaimsPrincipal principal;

        try
        {
            principal = handler.ValidateToken(token, parameters, out validatedToken);
        }
        catch
        {
            return GeneralResponse<ClaimsPrincipal>.Failure(DiccionarioMensajes.GE.NoAutorizado);
        }

        return GeneralResponse<ClaimsPrincipal>.Ok(principal);
    }
}