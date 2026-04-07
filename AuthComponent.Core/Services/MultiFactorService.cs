using AuthComponent.Core.Data;
using AuthComponent.Core.Interfaces;
using AuthComponent.Shared.Constants;
using AuthComponent.Shared.DTOs;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using AuthComponent.Core.Helpers;
using System.Text;

namespace AuthComponent.Core.Services
{
    internal class MultiFactorService(
        AppDbContext _context,
        IGeneralService _generalService,
        ThrottleService _throttle
    ) : IMultiFactorService
    {
        public async Task<GeneralResponse<List<string>>> Get2FAsEnablesAsync(Obtener2FAHabilitadosRequest request)
        {
            try
            {
                var accessValid = await AccessSessionValidate(request.Access);

                if (!accessValid)
                    return GeneralResponse<List<string>>.Failure(DiccionarioMensajes.GE.NoAutorizado);

                var dobleFactores = await _context.Cat_DobleFactor
                    .Where(cd => cd.Activo)
                    .Select(cd => cd.Clave)
                    .ToListAsync();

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

                var sesion = await _context.UsuarioSesion
                    .Include(us => us.Plataforma)
                    .Include(us => us.Usuario)
                        .ThenInclude(u => u.DobleFactores) // Incluimos la tabla intermedia de MFA
                            .ThenInclude(df => df.TipoDobleFactor) // Incluimos el catálogo de MFA para obtener la Clave
                    .FirstOrDefaultAsync(us => us.Nonce == Nonce);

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

                var sesion = await _context.UsuarioSesion
                    .Include(us => us.Usuario)
                        .ThenInclude(u => u.DobleFactores)
                            .ThenInclude(df => df.TipoDobleFactor)
                    .FirstOrDefaultAsync(us => us.Nonce == Nonce);

                if (sesion == null || sesion.Expira < DateTime.Now || !sesion.Activo || sesion.Tipo != "multifactor")
                    return GeneralResponse<bool>.Failure(DiccionarioMensajes.GE.NoAutorizado);

                var DobleFAHabilitado = sesion.Usuario.DobleFactores.Select(df => df.TipoDobleFactor.Clave == request.Clave && df.TipoDobleFactor.Activo).FirstOrDefault();
                // Validar si tiene habilitado ese doble factor
                if (!DobleFAHabilitado)
                    return GeneralResponse<bool>.Failure(DiccionarioMensajes.GE.Mensaje("Este usuario no tiene habilitado esta opción de doble verificación"));



            } catch
            {
                return GeneralResponse<bool>.Failure(DiccionarioMensajes.GE.ServerError);
            }
        }

        #region [Métodos Privados]
        private async Task<bool> AccessSessionValidate(string Access)
        {
            // 1. Versión
            var version = await _generalService.GetConfigDb("VERSION_APP");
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
                await _generalService.RegSesionLog(Nonce, "obtener-data-mlf", false, null, throttleBase.Razon);
                return false;
            }

            // 4. Verificar HMAC
            var semilla = await _generalService.GetConfigDb("SEMILLA_FIRMA");
            var firmaEsperada = _generalService.GenerateHmac(Nonce.ToString(), semilla);
            var firmaEsperadaBytes = Encoding.UTF8.GetBytes(firmaEsperada);
            var firmaRecibidaBytes = Encoding.UTF8.GetBytes(partes[2]);

            if (!CryptographicOperations.FixedTimeEquals(firmaRecibidaBytes, firmaEsperadaBytes))
            {
                await _generalService.RegSesionLog(Nonce, "obtener-data-mlf", false, null, "HMAC inválido");
                return false;
            }

            return true;
        }
        #endregion
    }
}
