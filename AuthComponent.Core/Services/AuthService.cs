using AuthComponent.Core.Data;
using AuthComponent.Core.Interfaces;
using AuthComponent.Shared.Constants;
using AuthComponent.Shared.DTOs;
using AuthComponent.Shared.Models.Informacion;
using AuthComponent.Shared.Models.Seguridad;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace AuthComponent.Core.Services
{
    public class AuthService(
        AppDbContext context, 
        IConfiguration configuration,
        ISeguridadService seguridadService
    ) : IAuthService
    {
        public async Task<GeneralResponse<LoginDto>> LoginAsync(LoginRequest request)
        {
            // 1. Recuperamos la plataforma Y sus relaciones
            var plataforma = await context.Plataformas
                .Include(p => p.PlataformasAuth)
                .ThenInclude(r => r.PlataformaAuth)
                .FirstOrDefaultAsync(p => p.AppKey == request.AppKey);

            if (plataforma == null)
                return GeneralResponse<LoginDto>.Failure(DiccionarioMensajes.AUTH.PlataformaNoExiste);

            // 2. Buscamos la configuración específica para este tipo de login
            var relacionAuth = plataforma.PlataformasAuth?
                .FirstOrDefault(r => r.PlataformaAuthId == request.PlatAuthId && r.Activa);

            if (relacionAuth == null || relacionAuth.PlataformaAuth == null)
                return GeneralResponse<LoginDto>.Failure(DiccionarioMensajes.AUTH.PlataformaSinPermiso);


            // 3. Decidimos el flujo (Interno / Externo)
            if (relacionAuth.PlataformaAuth.bInterna)
            {
                return await ProcesarLoginInterno(request);
            } 
            else 
            {
                return await ProcesarLoginExterno(relacionAuth.PlataformaAuth, request);
            }
        }

        private async Task<GeneralResponse<LoginDto>> ProcesarLoginInterno(LoginRequest request)
        {
            var usuario = await context.Usuarios.FirstOrDefaultAsync(u => u.Usuario == request.Usuario);

            // Validación 1: Existencia de usuario
            if (usuario == null)
                return GeneralResponse<LoginDto>.Failure(DiccionarioMensajes.AUTH.UsuarioNoExiste);

            // Validación 2: Usuario activo y no Bloqueado
            if (!usuario.Activa || usuario.bBloqueo)
                return GeneralResponse<LoginDto>.Failure(DiccionarioMensajes.AUTH.UsuarioBloqueado);

            // Validación 3: Contraseña
            if(!VerificarPassword(request.Password!, usuario.Pwd!))
            {
                await RegistrarBitacoraAsync(usuario.Id, request, "Error");
                return GeneralResponse<LoginDto>.Failure(DiccionarioMensajes.AUTH.ContraseñaInvalida);
            }

            // 1. Generamos token
            var token = GenerarTokenJwt(usuario);

            //Registramos en bitacora
            await RegistrarBitacoraAsync(usuario.Id, request, "Exito");

            return GeneralResponse<LoginDto>.Ok(new LoginDto
            { 
                Token = token,
                UrlReturn = ""
            }, "Inicio de sesión exitoso");
        }

        private async Task<GeneralResponse<LoginDto>> ProcesarLoginExterno(PlataformasAuth data, LoginRequest request)
        {
            // Aqui haremos una peticion post a la plataforma externa
            return GeneralResponse<LoginDto>.Failure(DiccionarioMensajes.GE.ServerError);
        }

        public async Task<bool> ValidarPermisosAsync(string appKey, int platAuthId)
        {
            return await context.Plataformas
                .AsNoTracking()
                .AnyAsync(p => p.AppKey == appKey &&
                               p.PlataformasAuth!.Any(r => r.PlataformaAuthId == platAuthId && r.Activa));
        }

        // ==========================================
        // Helpers
        // ==========================================
        private async Task RegistrarBitacoraAsync(long? usuarioId, LoginRequest request, string mensaje)
        {
            var ipCliente = seguridadService.ObtenerIpCliente();
            var dominioOrigen = seguridadService.ObtenerDominioOrigen();
            var cliente = seguridadService.ObtenerCliente();

            var bitacora = new Bitacora
            {
                IpPublica = ipCliente,
                IpPrivada = ipCliente,
                Origen = dominioOrigen,
                Cliente = cliente,
            };

            context.Bitacora.Add(bitacora);
            await context.SaveChangesAsync();

            var detalle = new Det_BitacoraSesion
            {
                BitacoraId = bitacora.Id,
                UsuarioId = usuarioId.HasValue ? (int) usuarioId.Value : 0,
                PlataformaId = 1,
                PlataAuthId = request.PlatAuthId!.Value,
                Tipo = request.Tipo!,
                Entrada = System.Text.Json.JsonSerializer.Serialize(request),
                Respuesta = mensaje,
                DtCreacion = DateTime.UtcNow
            };

            context.Det_BitacoraSession.Add(detalle);
            await context.SaveChangesAsync();
        }

        private string GenerarTokenJwt(Usuarios usuario)
        {
            var key = configuration["Configuracion:Key"] ?? "AuthYucatanGob2025";
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
            var crendentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, usuario.Correo),
                new Claim("Nombre", $"{usuario.Nombres} {usuario.ApellidoPaterno}")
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

        private bool VerificarPassword(string password, string currentPassword)
        {
            return BCrypt.Net.BCrypt.Verify(password, currentPassword);
        }
    }
}
