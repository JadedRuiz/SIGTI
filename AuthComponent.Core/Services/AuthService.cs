using AuthComponent.Core.Interfaces.Repositories;
using AuthComponent.Core.Interfaces.Services;
using AuthComponent.Shared.Constants;
using AuthComponent.Shared.DTOs;
using AuthComponent.Shared.Models.Informacion;
using Microsoft.Extensions.Configuration;
using System.Text;

namespace AuthComponent.Core.Services
{
    public class AuthService(
        IPlataformasRepository _repoPlatform,
        IUsuarioRepository _repoUser,
        IAccesoRepository _repoAcceso,
        IConfiguration _configuration,
        ISeguridadService _seguridadService,
        ITokenService _tokenService,
        ICryptoService _crypto,
        IConfigService _config
    ) : IAuthService
    {
        public async Task<GeneralResponse<LoginDto>> LoginAsync(LoginRequest request)
        {
            // 1. Recuperamos la plataforma Y sus relaciones
            var plataforma = await _repoPlatform.GetPlataformIncludePlatformAuthByAppKey(request.AppKey);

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



        #region [Métodos Privados]
        private async Task<GeneralResponse<LoginDto>> ProcesarLoginInterno(LoginRequest req)
        {
            var usuario = await _repoUser.GetUserByUsernameAsync(req.Usuario);

            // Validación 1: Existencia de usuario
            if (usuario == null)
                return GeneralResponse<LoginDto>.Failure(DiccionarioMensajes.AUTH.UsuarioNoExiste);

            // Validación 2: Usuario activo y no Bloqueado
            if (!usuario.Activa || usuario.bBloqueo)
                return GeneralResponse<LoginDto>.Failure(DiccionarioMensajes.AUTH.UsuarioBloqueado);

            // Validación 3: Contraseña
            if (!VerificarPassword(req.Password!, usuario.Pwd!))
            {
                //await RegistrarBitacoraAsync(usuario.Id, request, "Error");
                return GeneralResponse<LoginDto>.Failure(DiccionarioMensajes.AUTH.ContraseñaInvalida);
            }

            // 1. Generamos token
            var jwtKey = await _config.GetConfigAsync("JWT_SECRET");
            var keyBytes = Encoding.UTF8.GetBytes(jwtKey);
            var token = _tokenService.GenerateSesionToken(usuario, keyBytes);

            //Registramos en bitacora
            //await RegistrarBitacoraAsync(usuario.Id, request, "Exito");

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
            return await _repoPlatform.ValidatePermisosByPlataformAuthIdAsync(platAuthId, appKey);
        }

        // ==========================================
        // Helpers
        // ==========================================
        //private async Task RegistrarBitacoraAsync(long? usuarioId, LoginRequest request, string mensaje)
        //{
        //    var ipCliente = _seguridadService.ObtenerIpCliente();
        //    var dominioOrigen = _seguridadService.ObtenerDominioOrigen();
        //    var cliente = _seguridadService.ObtenerCliente();

        //    var bitacora = new Bitacora
        //    {
        //        IpPublica = ipCliente,
        //        IpPrivada = ipCliente,
        //        Origen = dominioOrigen,
        //        Cliente = cliente,
        //    };

        //    _context.Bitacora.Add(bitacora);
        //    await _context.SaveChangesAsync();

        //    var detalle = new Det_BitacoraSesion
        //    {
        //        BitacoraId = bitacora.Id,
        //        UsuarioId = usuarioId.HasValue ? (int) usuarioId.Value : 0,
        //        PlataformaId = 1,
        //        PlataAuthId = request.PlatAuthId!.Value,
        //        Tipo = request.Tipo!,
        //        Entrada = System.Text.Json.JsonSerializer.Serialize(request),
        //        Respuesta = mensaje,
        //        DtCreacion = DateTime.UtcNow
        //    };

        //    _context.Det_BitacoraSession.Add(detalle);
        //    await _context.SaveChangesAsync();
        //}

        private bool VerificarPassword(string password, string currentPassword)
        {
            return BCrypt.Net.BCrypt.Verify(password, currentPassword);
        }
        #endregion
    }
}
