using AuthComponent.Core.Clases.Helpers;
using AuthComponent.Core.Interfaces.Repositories;
using AuthComponent.Core.Interfaces.Services;
using AuthComponent.Shared.Constants;
using AuthComponent.Shared.DTOs;
using AuthComponent.Shared.Models.Relacion;
using AuthComponent.Shared.Models.Seguridad;
using OtpNet;
using System.Security.Cryptography;
using System.Text;

namespace AuthComponent.Core.Services
{
    internal class MultiFactorService(
        IMultifactorRepository repository,
        IAccesoRepository repoAcceso,
        IPlataformasRepository repoPlataform,
        IUsuarioRepository repoUser,
        ITokenService _tokenService,
        ICryptoService _crypto,
        IConfigService _config,
        IThrottleService _throttle
    ) : IMultiFactorService
    {

        public async Task<GeneralResponse<GenerarAccesoMultifactorResponse>> MultifactorSessionGenerateAsync(GenenerarAccesoMultifactorRequest req, string origin)
        {
            // 1. Validaciones
            var jwtKey = await _config.GetConfigAsync("JWT_SECRET");
            var keyBytes = Encoding.UTF8.GetBytes(jwtKey);

            var validationResponse = await _tokenService.ValidateToken(req.SessionToken, keyBytes);

            if (!validationResponse.Success)
                return GeneralResponse<GenerarAccesoMultifactorResponse>.Failure(DiccionarioMensajes.GE.NoAutorizado);


            var principal = validationResponse.Data;
            var accesoIdStr = principal.FindFirst("accesoId")?.Value;
            var sesionIdStr = principal.FindFirst("sesionId")?.Value;
            var nonce = principal.FindFirst("nonce")?.Value;

            if (accesoIdStr == null || sesionIdStr == null || nonce == null)
                return GeneralResponse<GenerarAccesoMultifactorResponse>.Failure(DiccionarioMensajes.GE.NoAutorizado);

            var accesoId = int.Parse(accesoIdStr);
            var sesionId = int.Parse(sesionIdStr);

            var sesion = await repoAcceso.GetSesionConAccesoAsync(sesionId, accesoId, nonce);

            if (sesion == null || sesion.Expira < DateTime.UtcNow || sesion.Fingerprint != req.FingerPrint)
                return GeneralResponse<GenerarAccesoMultifactorResponse>.Failure(DiccionarioMensajes.GE.NoAutorizado);

            // 3: Comparación de URIs estandarizada
            var requestOriginUri = new Uri(origin).GetLeftPart(UriPartial.Authority);
            var urlApp = new Uri(sesion.Acceso.Dominio).GetLeftPart(UriPartial.Authority);
            var clientOriginUri = new Uri(req.ClientOrigin).GetLeftPart(UriPartial.Authority);

            if (requestOriginUri != urlApp || clientOriginUri != urlApp)
                return GeneralResponse<GenerarAccesoMultifactorResponse>.Failure(DiccionarioMensajes.GE.NoAutorizado);

            // 2. Recuperamos la plataforma
            var plataforma = await repoPlataform.GetPlataformByAppKey(sesion.Acceso.AppKey);

            if (plataforma == null)
                return GeneralResponse<GenerarAccesoMultifactorResponse>.Failure(DiccionarioMensajes.GE.NoAutorizado);

            // 3. Validamos si el usuario existe en la tabla
            var usuario = await repoUser.GetUserByEmailAsync(req.Correo);

            // 4. Si no existe lo agregamos
            if (usuario == null)
            {
                usuario = new Usuarios
                {
                    Nombres = req.Nombre,
                    ApellidoMaterno = req.ApellidoMaterno,
                    ApellidoPaterno = req.ApellidoPaterno,
                    Correo = req.Correo,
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

                await repoUser.AddUserAsync(usuario);
            }

            // 5. Validamos si para el Usuario y la Plataforma Existe una sesion Existente
            var accessoExistente = await repoUser.ExisteUsuarioSesionAsync(req.Correo, plataforma.Id);
                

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

            await repoUser.AddSesionUserAsync(newAcceso);
            await repoUser.SaveChangesAsync();

            // 6. Generación de Firma
            var acceso = await FirmarAcceso(newAcceso.Nonce.ToString());

            return GeneralResponse<GenerarAccesoMultifactorResponse>.Ok(new(
                jsonSigned: acceso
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
            var semilla = await _config.GetConfigAsync("SEMILLA_FIRMA");
            var firmaCalculada = _crypto.GenerateHmac(nonceStr, semilla);
            if (firmaRecibida != firmaCalculada)
                return GeneralResponse<bool>.Failure(DiccionarioMensajes.GE.NoAutorizado);

            // 3. Validar en Base de Datos (Vigencia y Estado)
            var nonceGuid = Guid.Parse(nonceStr);
            var sesion = await repoUser.GetSesionUserMultifactorByNonce(nonceGuid);

            if (sesion == null || !sesion.Activo || sesion.Expira < DateTime.Now)
            {
                return GeneralResponse<bool>.Failure(DiccionarioMensajes.GE.NoAutorizado);
            }

            return GeneralResponse<bool>.Ok(true);
        }

        public async Task<GeneralResponse<List<string>>> Get2FAsEnablesAsync(Obtener2FAHabilitadosRequest request)
        {
            try
            {
                var accessValid = await AccessSessionValidate(request.Access);

                if (!accessValid)
                    return GeneralResponse<List<string>>.Failure(DiccionarioMensajes.GE.NoAutorizado);

                var dobleFactores = await repository.GetEnablesTwoFactorsAsync();

                return GeneralResponse<List<string>>.Ok(dobleFactores);
            }
            catch
            {
                return GeneralResponse<List<string>>.Failure(DiccionarioMensajes.GE.ServerError);
            }
        }

        public async Task<GeneralResponse<ObtenerDatosSesionResponse>> GetAccessDataAsync(ObtenerDatosSesionRequest request)
        {
            try
            {
                var accessValid = await AccessSessionValidate(request.Access);

                if (!accessValid)
                    return GeneralResponse<ObtenerDatosSesionResponse>.Failure(DiccionarioMensajes.GE.NoAutorizado);

                Guid.TryParse(request.Access.Split('.')[1], out Guid Nonce);

                var sesion = await repoUser.GetSesionUserIncludesByNoceAsync(Nonce);

                if (sesion == null || sesion.Expira < DateTime.Now || !sesion.Activo || sesion.Tipo != "multifactor")
                    return GeneralResponse<ObtenerDatosSesionResponse>.Failure(DiccionarioMensajes.GE.NoAutorizado);

                // Si la sesion de multifactor es valida retornamos la informacion de acceso
                return GeneralResponse<ObtenerDatosSesionResponse>.Ok(new ObtenerDatosSesionResponse
                {
                    Plataforma = sesion.Plataforma.Nombre,
                    Correo = sesion.Usuario.Correo.MaskEmail(),
                    Nombre = sesion.Usuario.Nombres,

                    // Asumiendo que la propiedad de tu response se llama DobleFactores
                    DobleFactores = sesion.Usuario.DobleFactores.Select(d => new UserMultifactors
                    {
                        Clave = d.TipoDobleFactor.Clave,
                        Habilitado = d.Activa
                    }).ToList()
                });
            }
            catch
            {
                return GeneralResponse<ObtenerDatosSesionResponse>.Failure(DiccionarioMensajes.GE.ServerError);
            }
        }

        public async Task<GeneralResponse<bool>> ChallengeGenerateAsync(GenerarDesafio2FA request)
        {
            try
            {
                var accessValid = await AccessSessionValidate(request.Access);

                if (!accessValid)
                    return GeneralResponse<bool>.Failure(DiccionarioMensajes.GE.NoAutorizado);

                Guid.TryParse(request.Access.Split('.')[1], out Guid Nonce);

                var sesion = await repoUser.GetSesionUserIncludeUserByNoceAsync(Nonce);

                if (sesion == null || sesion.Expira < DateTime.Now || !sesion.Activo || sesion.Tipo != "multifactor")
                    return GeneralResponse<bool>.Failure(DiccionarioMensajes.GE.NoAutorizado);

                var DobleFAHabilitado = sesion.Usuario.DobleFactores.Select(df => df.TipoDobleFactor.Clave == request.Clave && df.TipoDobleFactor.Activo).FirstOrDefault();
                // Validar si tiene habilitado ese doble factor
                if (!DobleFAHabilitado)
                    return GeneralResponse<bool>.Failure(DiccionarioMensajes.GE.Mensaje("Este usuario no tiene habilitado esta opción de doble verificación"));


                return GeneralResponse<bool>.Ok(true);
            } catch
            {
                return GeneralResponse<bool>.Failure(DiccionarioMensajes.GE.ServerError);
            }
        }

        #region [Métodos Privados]
        private async Task<bool> AccessSessionValidate(string Access)
        {
            // 1. Versión
            var version = await _config.GetConfigAsync("VERSION_APP");
            var partes = Access.Split('.');

            if (partes.Length < 3)
                return false;

            if (partes[0] != version)
                return false;

            // 2. Parsear Access
            if (!Guid.TryParse(partes[1], out Guid Nonce))
                return false;

            // 3. Rate Limit base
            var throttleBase = _throttle.VerificarRateLimit(partes[1], "standard");
            if (throttleBase.Bloqueado)
            {
                //await _generalService.RegSesionLog(Nonce, "obtener-data-mlf", false, null, throttleBase.Razon);
                return false;
            }

            // 4. Verificar HMAC
            var semilla = await _config.GetConfigAsync("SEMILLA_FIRMA");
            var firmaEsperada = _crypto.GenerateHmac(Nonce.ToString(), semilla);
            var firmaEsperadaBytes = Encoding.UTF8.GetBytes(firmaEsperada);
            var firmaRecibidaBytes = Encoding.UTF8.GetBytes(partes[2]);

            if (!CryptographicOperations.FixedTimeEquals(firmaRecibidaBytes, firmaEsperadaBytes))
            {
                //await _generalService.RegSesionLog(Nonce, "obtener-data-mlf", false, null, "HMAC inválido");
                return false;
            }

            return true;
        }

        private async Task<string> FirmarAcceso(string Nonce)
        {
            var semilla = await _config.GetConfigAsync("SEMILLA_FIRMA");
            var version = await _config.GetConfigAsync("VERSION_APP");
            var payload = Nonce;
            var firma = _crypto.GenerateHmac(payload, semilla);
            return $"{version}.{payload}.{firma}";
        }
        #endregion
    }
}
