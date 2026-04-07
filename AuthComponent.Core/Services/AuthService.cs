using AuthComponent.Core.Data;
using AuthComponent.Core.Interfaces;
using AuthComponent.Shared.Constants;
using AuthComponent.Shared.DTOs;
using AuthComponent.Shared.Models.Informacion;
using AuthComponent.Shared.Models.Relacion;
using AuthComponent.Shared.Models.Seguridad;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using OtpNet;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace AuthComponent.Core.Services
{
    public class AuthService(
        AppDbContext _context, 
        IConfiguration _configuration,
        ISeguridadService _seguridadService
    ) : IAuthService
    {
        private readonly GeneralService _generalService = new(_context);

        public async Task<GeneralResponse<LoginDto>> LoginAsync(LoginRequest request)
        {
            // 1. Recuperamos la plataforma Y sus relaciones
            var plataforma = await _context.Plataformas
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

        public async Task<GeneralResponse<GenerarAccesoMultifactorResponse>> MultifactorSessionGenerateAsync(GenenerarAccesoMultifactorRequest request, string origin)
        {
            // 1. Validaciones
            var handler = new JwtSecurityTokenHandler();
            var jwtKey = await _generalService.GetConfigDb("JWT_SECRET");
            var keyBytes = Encoding.UTF8.GetBytes(jwtKey);

            var generalResponse = await _generalService.ValidateToken(handler, request.SessionToken, keyBytes);

            if (!generalResponse.Success)
                return GeneralResponse<GenerarAccesoMultifactorResponse>.Failure(DiccionarioMensajes.GE.NoAutorizado);

            // Extracción segura de Claims para evitar NullReferenceException
            var accesoClaim = generalResponse.Data.FindFirstValue("accesoId");
            var sesionClaim = generalResponse.Data.FindFirstValue("sesionId");
            var nonce = generalResponse.Data.FindFirstValue("nonce");

            if (string.IsNullOrEmpty(accesoClaim) || string.IsNullOrEmpty(sesionClaim) || string.IsNullOrEmpty(nonce))
                return GeneralResponse<GenerarAccesoMultifactorResponse>.Failure(DiccionarioMensajes.GE.NoAutorizado);

            var accesoId = int.Parse(accesoClaim);
            var sesionId = int.Parse(sesionClaim);

            var sesion = await _context.Sesiones
                .Include(s => s.Acceso)
                .FirstOrDefaultAsync(s => s.Id == sesionId && s.AccesoId == accesoId && s.Nonce == nonce);

            if (sesion == null || sesion.Expira < DateTime.UtcNow || sesion.Fingerprint != request.FingerPrint)
                return GeneralResponse<GenerarAccesoMultifactorResponse>.Failure(DiccionarioMensajes.GE.NoAutorizado);

            // 3: Comparación de URIs estandarizada
            var requestOriginUri = new Uri(origin).GetLeftPart(UriPartial.Authority);
            var urlApp = new Uri(sesion.Acceso.Dominio).GetLeftPart(UriPartial.Authority);
            var clientOriginUri = new Uri(request.ClientOrigin).GetLeftPart(UriPartial.Authority);

            if (requestOriginUri != urlApp || clientOriginUri != urlApp)
                return GeneralResponse<GenerarAccesoMultifactorResponse>.Failure(DiccionarioMensajes.GE.NoAutorizado);

            // 2. Recuperamos la plataforma
            var plataforma = await _context.Plataformas.FirstOrDefaultAsync(p => p.AppKey == sesion.Acceso.AppKey);

            if (plataforma == null)
                return GeneralResponse<GenerarAccesoMultifactorResponse>.Failure(DiccionarioMensajes.GE.NoAutorizado);

            // 3. Validamos si el usuario existe en la tabla
            var usuario = await _context.Usuarios.FirstOrDefaultAsync(us => us.Correo == request.Correo);

            // 4. Si no existe lo agregamos
            if (usuario == null)
            {
                usuario = new Usuarios
                {
                    Nombres = request.Nombre,
                    ApellidoMaterno = request.ApellidoMaterno,
                    ApellidoPaterno = request.ApellidoPaterno,
                    Correo = request.Correo,
                    NoIntentos = 5,
                    bBloqueo = false,
                    PrimerLogin = true,
                    ResetPassword = false,
                    Activa = true,
                    Tipo = 3
                };

                var secretKey = KeyGeneration.GenerateRandomKey(20);

                usuario.DobleFactores.Add(new Usuario_DobleFactor
                {
                    DobleFactorId = 1,
                    Codigo = "",
                    DtConfirmacion = DateOnly.FromDateTime(DateTime.Now),
                    Activa = true
                });

                _context.Usuarios.Add(usuario);
            }

            // 5. Validamos si para el Usuario y la Plataforma Existe una sesion Existente
            var accessoExistente = await _context.UsuarioSesion
                .FirstOrDefaultAsync(us => us.Usuario.Correo == request.Correo && us.PlataformaId == plataforma.Id && us.Activo);

            if (accessoExistente != null)
            {
                accessoExistente.Activo = false;
            }

            // Creamos la nueva sesion
            var newAcceso = new UsuarioSesion
            {
                PlataformaId = plataforma.Id,
                Usuario = usuario,
                Nonce = Guid.NewGuid(),
                Tipo = "multifactor",
                Expira = DateTime.Now.AddMinutes(10),
                CreadaEn = DateTime.Now,
                Activo = true
            };

            _context.UsuarioSesion.Add(newAcceso);
            await _context.SaveChangesAsync();

            // 6. Generación de Firma
            var semilla = await _generalService.GetConfigDb("SEMILLA_FIRMA");
            var version = await _generalService.GetConfigDb("VERSION_APP");
            var payload = newAcceso.Nonce.ToString();
            var firma = _generalService.GenerateHmac(payload, semilla);
            var accesoMulId = $"{version}.{payload}.{firma}";

            return GeneralResponse<GenerarAccesoMultifactorResponse>.Ok(new(
                jsonSigned: accesoMulId
            ));
        }


        public async Task<GeneralResponse<bool>> ValidateMfaTokenAsync(string token)
        {
            if (string.IsNullOrEmpty(token))
                return GeneralResponse<bool>.Failure(DiccionarioMensajes.GE.NoAutorizado);

            var parts = token.Split('.');
            if (parts.Length != 3)
                return GeneralResponse<bool>.Failure(DiccionarioMensajes.GE.NoAutorizado);

            var nonceStr = parts[1];
            var firmaRecibida = parts[2];

            // 2. Validar la firma matemática (Para asegurar que no lo alteraron)
            var semilla = await _generalService.GetConfigDb("SEMILLA_FIRMA");
            var firmaCalculada = _generalService.GenerateHmac(nonceStr, semilla);
            if (firmaRecibida != firmaCalculada)
                return GeneralResponse<bool>.Failure(DiccionarioMensajes.GE.NoAutorizado);

            // 3. Validar en Base de Datos (Vigencia y Estado)
            var nonceGuid = Guid.Parse(nonceStr);
            var sesion = await _context.UsuarioSesion
                .FirstOrDefaultAsync(s => s.Nonce == nonceGuid && s.Tipo == "multifactor");

            if (sesion == null || !sesion.Activo || sesion.Expira < DateTime.Now)
            {
                return GeneralResponse<bool>.Failure(DiccionarioMensajes.GE.NoAutorizado);
            }

            return GeneralResponse<bool>.Ok(true);
        }

        #region [Métodos Privados]
        private async Task<GeneralResponse<LoginDto>> ProcesarLoginInterno(LoginRequest request)
        {
            var usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.Usuario == request.Usuario);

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
            return await _context.Plataformas
                .AsNoTracking()
                .AnyAsync(p => p.AppKey == appKey &&
                               p.PlataformasAuth!.Any(r => r.PlataformaAuthId == platAuthId && r.Activa));
        }

        // ==========================================
        // Helpers
        // ==========================================
        private async Task RegistrarBitacoraAsync(long? usuarioId, LoginRequest request, string mensaje)
        {
            var ipCliente = _seguridadService.ObtenerIpCliente();
            var dominioOrigen = _seguridadService.ObtenerDominioOrigen();
            var cliente = _seguridadService.ObtenerCliente();

            var bitacora = new Bitacora
            {
                IpPublica = ipCliente,
                IpPrivada = ipCliente,
                Origen = dominioOrigen,
                Cliente = cliente,
            };

            _context.Bitacora.Add(bitacora);
            await _context.SaveChangesAsync();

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

            _context.Det_BitacoraSession.Add(detalle);
            await _context.SaveChangesAsync();
        }

        private string GenerarTokenJwt(Usuarios usuario)
        {
            var key = _configuration["Configuracion:Key"] ?? "AuthYucatanGob2025";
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
        #endregion
    }
}
