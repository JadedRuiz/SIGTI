using AuthComponent.Core.Data;
using AuthComponent.Core.Interfaces;
using AuthComponent.Shared.Constants;
using AuthComponent.Shared.DTOs;
using AuthComponent.Shared.Models.Log;
using AuthComponent.Shared.Models.Relacion;
using AuthComponent.Shared.Models.Seguridad;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace AuthComponent.Core.Services
{
    internal class AccesoService(
        AppDbContext _context,
        ThrottleService _throttle,
        IGeneralService _generalService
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

            _context.Accesos.Add(acceso);
            await _context.SaveChangesAsync();

            var permisos = req.Permisos.Select(p => new AccesoComponente
            {
                AccesoId = acceso.Id,
                ComponenteId = p.ComponenteId,
            }).ToList();

            _context.AccesoComponentes.AddRange(permisos);
            await _context.SaveChangesAsync();

            var url = await FirmarAcceso(acceso.PublicId);

            return GeneralResponse<string>.Ok(url);
        }

        public async Task<GeneralResponse<IniciarSesionResponse>> LoginAsync(IniciarSesionRequest req, string origin)
        {
            // 1. Versión
            var version = await _generalService.GetConfigDb("VERSION_APP");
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
            var semilla = await _generalService.GetConfigDb("SEMILLA_FIRMA");
            var firmaEsperada = _generalService.GenerateHmac(publicId.ToString(), semilla);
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
            var acceso = await _context.Accesos
                .FirstOrDefaultAsync(a => a.PublicId == publicId && a.Activo);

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
            if (acceso.Vigencia < DateTime.UtcNow)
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
            var sesionExistente = await _context.Sesiones
                .FirstOrDefaultAsync(s => s.AccesoId == acceso.Id
                                       && s.Fingerprint == req.Fingerprint
                                       && s.Expira > DateTime.UtcNow);

            Sesiones sesionAUsar;

            if (sesionExistente != null)
            {
                // 9A. REUTILIZAR SESIÓN: 
                // Ya tiene un lugar asignado, solo actualizamos su tiempo y rotamos el nonce por seguridad.
                sesionExistente.Expira = DateTime.UtcNow.AddMinutes(15);
                sesionExistente.Nonce = Guid.NewGuid().ToString("N");
                _context.Sesiones.Update(sesionExistente);

                sesionAUsar = sesionExistente;
            }
            else
            {
                // 9B. NUEVA SESIÓN:
                // Validamos si hay espacio para una sesión nueva (Sesiones concurrentes)
                var throttleSesiones = await _throttle.VerificarSesionesConcurrentesAsync(
                    req.AccesoId, acceso.Id, acceso.Tier, _context);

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
                _context.Sesiones.Add(sesionAUsar);
            }

            // 10. Cargar permisos
            var permisos = await _context.AccesoComponentes
                .Include(ac => ac.Componente)
                .Where(ac => ac.AccesoId == acceso.Id)
                .Select(ac => new PermisosResponse(ac.Componente.Clave, ac.PermisoRead, ac.PermisoRead, ac.PermisoAdmin))
                .ToListAsync();

            // 11. Guardar los cambios (ya sea el UPDATE o el INSERT)
            await _context.SaveChangesAsync();

            // 12. JWT firmado (Usando los datos de sesionAUsar)
            var jwtKey = await _generalService.GetConfigDb("JWT_SECRET");
            var keyBytes = Encoding.UTF8.GetBytes(jwtKey);

            var claims = new[]
            {
                new Claim("accesoId", acceso.Id.ToString()),
                new Claim("sesionId", sesionAUsar.Id.ToString()),
                new Claim("nonce",    sesionAUsar.Nonce),
                new Claim("tier",     acceso.Tier)
            };

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = sesionAUsar.Expira,
                Issuer = "AuthComponent",
                Audience = "YucatanGob",
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(keyBytes),
                    SecurityAlgorithms.HmacSha256Signature)
            };

            var handler = new JwtSecurityTokenHandler();
            var sessionToken = handler.WriteToken(handler.CreateToken(tokenDescriptor));

            await RegistrarLogAsync(req.AccesoId, sesionAUsar.Id, "iniciar-sesion", null, true, null);

            return GeneralResponse<IniciarSesionResponse>.Ok(
                new IniciarSesionResponse(sessionToken, permisos, sesionAUsar.Expira));
        }

        public async Task<GeneralResponse<ValidarAccionResponse>> AccionValidateAsync(
            ValidarAccionRequest req,
            string origin)
        {
            try
            {
                var handler = new JwtSecurityTokenHandler();

                // 1. Validar formato token
                if (!handler.CanReadToken(req.SessionToken))
                    return GeneralResponse<ValidarAccionResponse>.Failure(
                        DiccionarioMensajes.GE.NoAutorizado);

                // 2. Validar JWT
                var jwtKey = await _generalService.GetConfigDb("JWT_SECRET");
                var keyBytes = Encoding.UTF8.GetBytes(jwtKey);

                var parameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = "AuthComponent",
                    ValidateAudience = true,
                    ValidAudience = "YucatanGob",
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(keyBytes),
                    ClockSkew = TimeSpan.Zero
                };

                ClaimsPrincipal principal;
                SecurityToken validatedToken;

                try
                {
                    principal = handler.ValidateToken(req.SessionToken, parameters, out validatedToken);
                }
                catch
                {
                    return GeneralResponse<ValidarAccionResponse>.Failure(
                        DiccionarioMensajes.GE.NoAutorizado);
                }

                // 3. Obtener claims
                var accesoId = int.Parse(principal.FindFirst("accesoId")!.Value);
                var sesionId = int.Parse(principal.FindFirst("sesionId")!.Value);
                var nonce = principal.FindFirst("nonce")!.Value;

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
                var sesion = await _context.Sesiones
                    .Include(s => s.Acceso)
                    .FirstOrDefaultAsync(s =>
                        s.Id == sesionId &&
                        s.AccesoId == accesoId &&
                        s.Nonce == nonce);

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
                var permiso = await _context.AccesoComponentes
                    .Include(ac => ac.Componente)
                    .FirstOrDefaultAsync(ac =>
                        ac.AccesoId == accesoId &&
                        ac.Componente.Clave == req.WidgetClave);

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

                    await _context.SaveChangesAsync();

                    var claimsToRefresh = new[]
                    {
                        new Claim("accesoId", accesoId.ToString()),
                        new Claim("sesionId", sesionId.ToString()),
                        new Claim("nonce", newNonce),
                        new Claim("tier", sesion.Acceso.Tier)
                    };

                    var tokenDescriptor = new SecurityTokenDescriptor
                    {
                        Subject = new ClaimsIdentity(claimsToRefresh),
                        Expires = sesion.Expira,
                        Issuer = "AuthComponent",
                        Audience = "YucatanGob",
                        SigningCredentials = new SigningCredentials(
                            new SymmetricSecurityKey(keyBytes),
                            SecurityAlgorithms.HmacSha256Signature)
                    };

                    nuevoJwt = handler.WriteToken(handler.CreateToken(tokenDescriptor));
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

            var semilla = await _generalService.GetConfigDb("SEMILLA_FIRMA");
            var firmaEsperada = _generalService.GenerateHmac(publicId.ToString(), semilla);
            var firmaEsperadaBytes = Encoding.UTF8.GetBytes(firmaEsperada);
            var firmaRecibidaBytes = Encoding.UTF8.GetBytes(firma);

            if (!CryptographicOperations.FixedTimeEquals(firmaRecibidaBytes, firmaEsperadaBytes))
            {
                await RegistrarLogAsync(publicIdStr, null, "redirect-login", null,
                    false, "HMAC inválido");
                return GeneralResponse<bool>.Failure(
                    DiccionarioMensajes.GE.NoAutorizado);
            }

            var acceso = await _context.Accesos
                .FirstOrDefaultAsync(a => a.PublicId.ToString() == publicIdStr && a.Activo);

            if (acceso == null || acceso.Vigencia < DateTime.UtcNow)
                return GeneralResponse<bool>.Failure(DiccionarioMensajes.GE.Mensaje("Acceso inactivo o expirado"));

            var uriPedida = new Uri(req.ClientOrigin);
            var allowedHost = new Uri(acceso.Dominio).Host;

            if (uriPedida.Host != allowedHost)
                return GeneralResponse<bool>.Failure(DiccionarioMensajes.GE.Mensaje("URL de redirección no autorizada"));

            var tienePermiso = await _context.AccesoComponentes
                .AnyAsync(ac => ac.AccesoId == acceso.Id && ac.Componente.Clave == req.WidgetClave && (ac.PermisoRead || ac.PermisoAdmin));

            if (!tienePermiso)
                return GeneralResponse<bool>.Failure(DiccionarioMensajes.GE.Mensaje($"No tiene permiso para {req.WidgetClave}"));

            return GeneralResponse<bool>.Ok(true);
        }

        public async Task<GeneralResponse<RefrescarSesionResponse>> RefrescarSesionAsync(RefrescarSesionRequest req)
        {
            try
            {
                var handler = new JwtSecurityTokenHandler();
                var jwtKey = await _generalService.GetConfigDb("JWT_SECRET");
                var keyBytes = Encoding.UTF8.GetBytes(jwtKey);

                var generalResponse = await _generalService.ValidateToken(handler, req.SessionToken, keyBytes);

                if (!generalResponse.Success)
                    return GeneralResponse<RefrescarSesionResponse>.Failure(DiccionarioMensajes.GE.NoAutorizado);
                
                var accesoId = int.Parse(generalResponse.Data.FindFirstValue("accesoId").ToString());
                var sesionId = int.Parse(generalResponse.Data.FindFirstValue("sesionId").ToString());
                var nonce = generalResponse.Data.FindFirstValue("nonce").ToString();
                var tier = generalResponse.Data.FindFirstValue("tier").ToString();

                var sesion = await _context.Sesiones
                    .FirstOrDefaultAsync(s => s.Id == sesionId && s.AccesoId == accesoId && s.Nonce == nonce);

                if (sesion == null || sesion.Expira < DateTime.UtcNow || sesion.Fingerprint != req.Fingerprint)
                {
                    await RegistrarLogAsync(accesoId.ToString(), sesionId, "refrescar-sesion", null, false, "Intento de refresco inválido o secuestrado");
                    return GeneralResponse<RefrescarSesionResponse>.Failure(DiccionarioMensajes.GE.NoAutorizado);
                }

                string newNonce = Guid.NewGuid().ToString("N");
                sesion.Nonce = newNonce;
                sesion.Expira = DateTime.UtcNow.AddMinutes(15);
                await _context.SaveChangesAsync();

                var claimsToRefresh = new[]
                {
                    new Claim("accesoId", accesoId.ToString()),
                    new Claim("sesionId", sesionId.ToString()),
                    new Claim("nonce", newNonce),
                    new Claim("tier", tier)
                };

                var sessionTokenNuevo = _generalService.CreateToken(handler, claimsToRefresh, keyBytes, sesion.Expira);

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

            _context.AccesosLogs.Add(logAcceso);
            await _context.SaveChangesAsync();
        }

        private async Task<string> FirmarAcceso(Guid publicId)
        {
            var semilla = await _generalService.GetConfigDb("SEMILLA_FIRMA");
            var version = await _generalService.GetConfigDb("VERSION_APP");
            var payload = publicId.ToString();
            var firma = _generalService.GenerateHmac(payload, semilla);
            return $"{version}.{payload}.{firma}";
        }
    }
}