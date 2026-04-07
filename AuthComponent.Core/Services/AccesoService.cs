using AuthComponent.Core.Interfaces.Repositories;
using AuthComponent.Core.Interfaces.Services;
using AuthComponent.Shared.Constants;
using AuthComponent.Shared.DTOs;
using AuthComponent.Shared.Models.Log;
using AuthComponent.Shared.Models.Relacion;
using AuthComponent.Shared.Models.Seguridad;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace AuthComponent.Core.Services
{
    internal class AccesoService(
        IAccesoRepository _repository,
        IThrottleService _throttle,
        ITokenService _tokenService,
        ICryptoService _crypto,
        IConfigService _config
    ) : IAccesoService
    {
        public async Task<GeneralResponse<string>> CreateAccessAsync(CrearAccesoRequest req)
        {
            var acceso = new Accesos
            {
                PublicId = Guid.NewGuid(),
                AppKey = req.AppKey,
                Dominio = req.Dominio.ToLower().Trim(),
                Vigencia = req.Vigencia.ToUniversalTime(),
                Tier = req.Tier,
                Activo = true,
                CreadoEn = DateTime.UtcNow,
            };

            await _repository.SaveAccessAsync(acceso);
            await _repository.SaveChangesAsync();

            var permisos = req.Permisos.Select(p => new AccesoComponente
            {
                AccesoId = acceso.Id,
                ComponenteId = p.ComponenteId,
            }).ToList();

            await _repository.SaveAccesoComponentesAsync(permisos);
            await _repository.SaveChangesAsync();

            var url = await FirmarAcceso(acceso.PublicId);

            return GeneralResponse<string>.Ok(url);
        }

        public async Task<GeneralResponse<IniciarSesionResponse>> LoginAsync(IniciarSesionRequest req, string origin)
        {
            try
            {
                // 1. Versión
                var version = await _config.GetConfigAsync("VERSION_APP");
                if (req.Version != version)
                    return GeneralResponse<IniciarSesionResponse>.Failure(
                        DiccionarioMensajes.GE.VersionError);

                // 2. Parsear PublicId
                if (!Guid.TryParse(req.AccesoId, out var publicId))
                    return GeneralResponse<IniciarSesionResponse>.Failure(
                        DiccionarioMensajes.GE.NoAutorizado);

                // 3. Rate Limit base
                var throttleBase = _throttle.VerificarRateLimit(req.AccesoId, "standard");
                if (throttleBase.Bloqueado)
                {
                    await RegistrarLogAsync(req.AccesoId, null, "iniciar-sesion", null,
                        false, throttleBase.Razon);
                    return GeneralResponse<IniciarSesionResponse>.Failure(
                        DiccionarioMensajes.GE.DemasiadasSolicitudes);
                }

                // 4. Verificar HMAC
                var semilla = await _config.GetConfigAsync("SEMILLA_FIRMA");
                var firmaEsperada = _crypto.GenerateHmac(publicId.ToString(), semilla);
                var firmaEsperadaBytes = Encoding.UTF8.GetBytes(firmaEsperada);
                var firmaRecibidaBytes = Encoding.UTF8.GetBytes(req.Firma);

                if (!CryptographicOperations.FixedTimeEquals(firmaRecibidaBytes, firmaEsperadaBytes))
                {
                    await RegistrarLogAsync(req.AccesoId, null, "iniciar-sesion", null,
                        false, "HMAC inválido");
                    return GeneralResponse<IniciarSesionResponse>.Failure(
                        DiccionarioMensajes.GE.NoAutorizado);
                }

                // 5. Buscar acceso por PublicId
                var acceso = await _repository.GetByPublicIdAsync(publicId);

                if (acceso == null)
                {
                    await RegistrarLogAsync(req.AccesoId, null, "iniciar-sesion", null,
                        false, "Acceso no encontrado o inactivo");
                    return GeneralResponse<IniciarSesionResponse>.Failure(
                        DiccionarioMensajes.GE.NoAutorizado);
                }

                // 6. Ahora que conocemos el tier real, re-verificar con límite correcto
                var throttleTier = _throttle.VerificarRateLimit(req.AccesoId, acceso.Tier);
                if (throttleTier.Bloqueado)
                {
                    await RegistrarLogAsync(req.AccesoId, null, "iniciar-sesion", null,
                        false, throttleTier.Razon);
                    return GeneralResponse<IniciarSesionResponse>.Failure(
                        DiccionarioMensajes.GE.DemasiadasSolicitudes);
                }

                // 7. Validaciones ANTES de queries
                if (acceso.Vigencia < DateTime.Now)
                {
                    await RegistrarLogAsync(req.AccesoId, null, "iniciar-sesion", null,
                        false, "Acceso expirado");
                    return GeneralResponse<IniciarSesionResponse>.Failure(
                        DiccionarioMensajes.GE.NoAutorizado);
                }

                var uri = new Uri(origin);
                var allowedHost = new Uri(acceso.Dominio).Host;

                if (string.IsNullOrEmpty(origin) || uri.Host != allowedHost)
                {
                    await RegistrarLogAsync(req.AccesoId, null, "iniciar-sesion", null,
                        false, $"Dominio no autorizado: {origin}");
                    return GeneralResponse<IniciarSesionResponse>.Failure(
                        DiccionarioMensajes.GE.NoAutorizado);
                }

                // 8. Buscar si YA existe una sesión activa para este mismo dispositivo (Fingerprint)
                var sesionExistente = await _repository
                    .GetSesionActivaAsync(acceso.Id, req.Fingerprint);

                Sesiones sesionAUsar;

                if (sesionExistente != null)
                {
                    // 9A. REUTILIZAR SESIÓN: 
                    // Ya tiene un lugar asignado, solo actualizamos su tiempo y rotamos el nonce por seguridad.
                    sesionExistente.Expira = DateTime.UtcNow.AddMinutes(15);
                    sesionExistente.Nonce = Guid.NewGuid().ToString("N");
                    await _repository.UpdateSesionAsync(sesionExistente);

                    sesionAUsar = sesionExistente;
                }
                else
                {
                    // 9B. NUEVA SESIÓN:
                    // Validamos si hay espacio para una sesión nueva (Sesiones concurrentes)
                    var throttleSesiones = await _throttle.VerificarSesionesConcurrentesAsync(
                        req.AccesoId, acceso.Id, acceso.Tier);

                    if (throttleSesiones.Bloqueado)
                    {
                        await RegistrarLogAsync(req.AccesoId, null, "iniciar-sesion", null,
                            false, throttleSesiones.Razon);
                        return GeneralResponse<IniciarSesionResponse>.Failure(
                            DiccionarioMensajes.GE.DemasiadasSolicitudes);
                    }

                    // Spike anómalo — loguear pero no bloquear (solo observar al inicio)
                    if (_throttle.EsSpikeAnomalo(req.AccesoId))
                        await RegistrarLogAsync(req.AccesoId, null, "spike-anomalo", null,
                            true, $"Spike detectado en {req.AccesoId}");

                    // Crear sesión en base de datos
                    sesionAUsar = new Sesiones
                    {
                        AccesoId = acceso.Id,
                        Nonce = Guid.NewGuid().ToString("N"),
                        Fingerprint = req.Fingerprint,
                        Expira = DateTime.UtcNow.AddMinutes(15),
                        CreadaEn = DateTime.UtcNow
                    };
                    await _repository.AddSesionAsync(sesionAUsar);
                }

                // 10. Cargar permisos
                var permisos = await _repository.GetPermisosAsync(acceso.Id);

                // 11. Guardar los cambios (ya sea el UPDATE o el INSERT)
                //await _repository.SaveAccesoComponentesAsync(permisos);

                await _repository.SaveChangesAsync();

                // 12. JWT firmado (Usando los datos de sesionAUsar)
                var jwtKey = await _config.GetConfigAsync("JWT_SECRET");
                var keyBytes = Encoding.UTF8.GetBytes(jwtKey);

                var claims = new[]
                {
                new Claim("accesoId", acceso.Id.ToString()),
                new Claim("sesionId", sesionAUsar.Id.ToString()),
                new Claim("nonce",    sesionAUsar.Nonce),
                new Claim("tier",     acceso.Tier)
            };

                var sessionToken = _tokenService.GenerateToken(claims, sesionAUsar.Expira, keyBytes);

                await RegistrarLogAsync(req.AccesoId, sesionAUsar.Id, "iniciar-sesion", null, true, null);

                return GeneralResponse<IniciarSesionResponse>.Ok(
                    new IniciarSesionResponse(sessionToken, permisos, sesionAUsar.Expira));
            } catch (Exception ex)
            {
                return GeneralResponse<IniciarSesionResponse>.Failure(
                            DiccionarioMensajes.GE.ServerError);
            }
        }

        public async Task<GeneralResponse<ValidarAccionResponse>> AccionValidateAsync(
            ValidarAccionRequest req,
            string origin)
        {
            try
            {
                // 1. Validar formato token
                if (!_tokenService.CanReadToken(req.SessionToken))
                    return GeneralResponse<ValidarAccionResponse>.Failure(
                        DiccionarioMensajes.GE.NoAutorizado);

                // 2. Validar JWT
                var jwtKey = await _config.GetConfigAsync("JWT_SECRET");
                var keyBytes = Encoding.UTF8.GetBytes(jwtKey);

                var validationResponse = await _tokenService.ValidateToken(req.SessionToken, keyBytes);

                if (!validationResponse.Success)
                    return GeneralResponse<ValidarAccionResponse>.Failure(DiccionarioMensajes.GE.NoAutorizado);

                var principal = validationResponse.Data;

                // 3. Obtener claims
                var accesoIdStr = principal.FindFirst("accesoId")?.Value;
                var sesionIdStr = principal.FindFirst("sesionId")?.Value;
                var nonce = principal.FindFirst("nonce")?.Value;

                if (accesoIdStr == null || sesionIdStr == null || nonce == null)
                    return GeneralResponse<ValidarAccionResponse>.Failure(DiccionarioMensajes.GE.NoAutorizado);

                var accesoId = int.Parse(accesoIdStr);
                var sesionId = int.Parse(sesionIdStr);

                // 4. Rate limit base
                var throttle = _throttle.VerificarRateLimit(accesoId.ToString(), "standard");
                if (throttle.Bloqueado)
                {
                    await RegistrarLogAsync(accesoId.ToString(), sesionId,
                        "validar-accion", null, false, throttle.Razon);

                    return GeneralResponse<ValidarAccionResponse>.Failure(
                        DiccionarioMensajes.GE.DemasiadasSolicitudes);
                }

                // 5. Obtener sesión + acceso
                var sesion = await _repository.GetSesionConAccesoAsync(sesionId, accesoId, nonce);

                if (sesion == null)
                {
                    await RegistrarLogAsync(accesoId.ToString(), sesionId,
                        "validar-accion", null, false, "Sesión inválida");

                    return GeneralResponse<ValidarAccionResponse>.Failure(
                        DiccionarioMensajes.GE.NoAutorizado);
                }

                // 6. Expiración
                if (sesion.Expira < DateTime.UtcNow)
                {
                    await RegistrarLogAsync(accesoId.ToString(), sesionId,
                        "validar-accion", null, false, "Sesión expirada");

                    return GeneralResponse<ValidarAccionResponse>.Failure(
                        DiccionarioMensajes.GE.NoAutorizado);
                }

                // 7. Dominio
                var requestOriginUri = new Uri(origin);
                var urlApp = sesion.Acceso.Dominio;
                var myAllowedIframeOrigin = new Uri(urlApp);

                if (requestOriginUri != myAllowedIframeOrigin)
                {
                    await RegistrarLogAsync(accesoId.ToString(), sesionId, "validar-accion", null, false, "Origen de Iframe inválido");
                    return GeneralResponse<ValidarAccionResponse>.Failure(DiccionarioMensajes.GE.NoAutorizado);
                }

                var clientOriginUri = new Uri(req.ClientOrigin);
                var dbHostUri = new Uri(sesion.Acceso.Dominio);

                if (clientOriginUri != dbHostUri)
                {
                    await RegistrarLogAsync(accesoId.ToString(), sesionId, "validar-accion", null, false, "Dominio cliente no autorizado");
                    return GeneralResponse<ValidarAccionResponse>.Failure(DiccionarioMensajes.GE.NoAutorizado);
                }

                // 8. Fingerprint
                if (sesion.Fingerprint != req.Fingerprint)
                {
                    await RegistrarLogAsync(accesoId.ToString(), sesionId,
                        "validar-accion", null, false, "Fingerprint inválido");

                    return GeneralResponse<ValidarAccionResponse>.Failure(
                        DiccionarioMensajes.GE.NoAutorizado);
                }

                // 9. Permisos
                var permiso = await _repository.GetPermisoAsync(accesoId, req.WidgetClave);

                if (permiso == null)
                {
                    await RegistrarLogAsync(accesoId.ToString(), sesionId,
                        "validar-accion", null, false, "Componente no autorizado");

                    return GeneralResponse<ValidarAccionResponse>.Failure(
                        DiccionarioMensajes.GE.NoAutorizado);
                }

                bool autorizado = req.Permiso.ToLower() switch
                {
                    "read" => permiso.PermisoRead || permiso.PermisoAdmin,
                    "write" => permiso.PermisoWrite || permiso.PermisoAdmin,
                    "admin" => permiso.PermisoAdmin,
                    _ => false
                };

                if (!autorizado)
                {
                    await RegistrarLogAsync(accesoId.ToString(), sesionId,
                        "validar-accion", null, false, "Permiso denegado");

                    return GeneralResponse<ValidarAccionResponse>.Failure(
                        DiccionarioMensajes.GE.NoAutorizado);
                }

                // 10. Rotación de nonce (opcional)
                string newNonce = sesion.Nonce;
                bool nuevo = false;
                string? nuevoJwt = null;
                DateTime? nuevaExpiracion = null;

                if (req.bNewAcceso)
                {
                    newNonce = Guid.NewGuid().ToString("N");
                    sesion.Nonce = newNonce;
                    sesion.Expira = DateTime.UtcNow.AddMinutes(15);
                    nuevo = true;
                    nuevaExpiracion = sesion.Expira;

                    await _repository.SaveChangesAsync();

                    var claimsToRefresh = new[]
                    {
                        new Claim("accesoId", accesoId.ToString()),
                        new Claim("sesionId", sesionId.ToString()),
                        new Claim("nonce", newNonce),
                        new Claim("tier", sesion.Acceso.Tier)
                    };

                    nuevoJwt = _tokenService.GenerateToken(claimsToRefresh, sesion.Expira, keyBytes);
                }

                await RegistrarLogAsync(accesoId.ToString(), sesionId,
                    "validar-accion", permiso.ComponenteId, true, null);

                return GeneralResponse<ValidarAccionResponse>.Ok(
                    new ValidarAccionResponse(newNonce, nuevo));
            }
            catch (Exception ex)
            {
                await RegistrarLogAsync(null, null,
                    "validar-accion", null, false, ex.Message);

                return GeneralResponse<ValidarAccionResponse>.Failure(
                    DiccionarioMensajes.GE.ServerError);
            }
        }

        public async Task<GeneralResponse<bool>> RedirectlientValidateAsync(ValidarRedirectRequest req)
        {
            var partes = req.ClientAccess.Split('.');
            if (partes.Length != 3) return GeneralResponse<bool>.Failure(DiccionarioMensajes.GE.Mensaje("Credencial inválida"));

            var publicIdStr = partes[1];
            var firma = partes[2];

            if (!Guid.TryParse(publicIdStr, out var publicId))
                return GeneralResponse<bool>.Failure(
                    DiccionarioMensajes.GE.NoAutorizado);

            var semilla = await _config.GetConfigAsync("SEMILLA_FIRMA");
            var firmaEsperada = _crypto.GenerateHmac(publicId.ToString(), semilla);
            var firmaEsperadaBytes = Encoding.UTF8.GetBytes(firmaEsperada);
            var firmaRecibidaBytes = Encoding.UTF8.GetBytes(firma);

            if (!CryptographicOperations.FixedTimeEquals(firmaRecibidaBytes, firmaEsperadaBytes))
            {
                await RegistrarLogAsync(publicIdStr, null, "redirect-login", null,
                    false, "HMAC inválido");
                return GeneralResponse<bool>.Failure(
                    DiccionarioMensajes.GE.NoAutorizado);
            }

            var acceso = await _repository.GetByPublicIdStringAsync(publicIdStr);

            if (acceso == null || acceso.Vigencia < DateTime.UtcNow)
                return GeneralResponse<bool>.Failure(DiccionarioMensajes.GE.Mensaje("Acceso inactivo o expirado"));

            var uriPedida = new Uri(req.ClientOrigin);
            var allowedHost = new Uri(acceso.Dominio).Host;

            if (uriPedida.Host != allowedHost)
                return GeneralResponse<bool>.Failure(DiccionarioMensajes.GE.Mensaje("URL de redirección no autorizada"));

            var tienePermiso = await _repository.TienePermisoAsync(acceso.Id, req.WidgetClave);

            if (!tienePermiso)
                return GeneralResponse<bool>.Failure(DiccionarioMensajes.GE.Mensaje($"No tiene permiso para {req.WidgetClave}"));

            return GeneralResponse<bool>.Ok(true);
        }

        public async Task<GeneralResponse<RefrescarSesionResponse>> RefrescarSesionAsync(RefrescarSesionRequest req)
        {
            try
            {
                var jwtKey = await _config.GetConfigAsync("JWT_SECRET");
                var keyBytes = Encoding.UTF8.GetBytes(jwtKey);

                var validationResponse = await _tokenService.ValidateToken(req.SessionToken, keyBytes);

                if (!validationResponse.Success)
                    return GeneralResponse<RefrescarSesionResponse>.Failure(DiccionarioMensajes.GE.NoAutorizado);

                var principal = validationResponse.Data;
                var accesoIdStr = principal.FindFirst("accesoId")?.Value;
                var sesionIdStr = principal.FindFirst("sesionId")?.Value;
                var nonce = principal.FindFirst("nonce")?.Value;
                var tier = principal.FindFirst("tier")?.Value;

                if (accesoIdStr == null || sesionIdStr == null || nonce == null || tier == null)
                {
                    await RegistrarLogAsync(null, null, "refrescar-sesion", null, false, "Faltan claims en el token");
                    return GeneralResponse<RefrescarSesionResponse>.Failure(DiccionarioMensajes.GE.NoAutorizado);
                }

                var accesoId = int.Parse(accesoIdStr);
                var sesionId = int.Parse(sesionIdStr);
                var sesion = await _repository.GetSesionConAccesoAsync(sesionId, accesoId, nonce);

                if (sesion == null || sesion.Expira < DateTime.UtcNow || sesion.Fingerprint != req.Fingerprint)
                {
                    await RegistrarLogAsync(accesoId.ToString(), sesionId, "refrescar-sesion", null, false, "Intento de refresco inválido o secuestrado");
                    return GeneralResponse<RefrescarSesionResponse>.Failure(DiccionarioMensajes.GE.NoAutorizado);
                }

                string newNonce = Guid.NewGuid().ToString("N");
                sesion.Nonce = newNonce;
                sesion.Expira = DateTime.UtcNow.AddMinutes(15);
                await _repository.SaveChangesAsync();

                var claimsToRefresh = new[]
                {
                    new Claim("accesoId", accesoId.ToString()),
                    new Claim("sesionId", sesionId.ToString()),
                    new Claim("nonce", newNonce),
                    new Claim("tier", tier)
                };

                var sessionTokenNuevo = _tokenService.GenerateToken(claimsToRefresh, sesion.Expira, keyBytes);

                await RegistrarLogAsync(accesoId.ToString(), sesionId, "refrescar-sesion", null, true, "Sesión extendida exitosamente");

                return GeneralResponse<RefrescarSesionResponse>.Ok(
                    new RefrescarSesionResponse(sessionTokenNuevo, sesion.Expira));
            }
            catch (Exception ex)
            {
                await RegistrarLogAsync(null, null, "refrescar-sesion", null, false, ex.Message);
                return GeneralResponse<RefrescarSesionResponse>.Failure(DiccionarioMensajes.GE.ServerError);
            }
        }

        private async Task RegistrarLogAsync(string? publicId, int? sessionId, string? accion, int? componenteId, bool exitoso, string? razon)
        {
            var logAcceso = new AccesosLog
            {
                PublicId = publicId,
                SesionId = sessionId,
                Accion = accion,
                ComponenteId = componenteId,
                Exitoso = exitoso,
                RazonFallo = razon,
                CreadoEn = DateTime.UtcNow
            };

            await _repository.SaveLogAsync(logAcceso);
            await _repository.SaveChangesAsync();
        }

        private async Task<string> FirmarAcceso(Guid publicId)
        {
            var semilla = await _config.GetConfigAsync("SEMILLA_FIRMA");
            var version = await _config.GetConfigAsync("VERSION_APP");
            var payload = publicId.ToString();
            var firma = _crypto.GenerateHmac(payload, semilla);
            return $"{version}.{payload}.{firma}";
        }
    }
}