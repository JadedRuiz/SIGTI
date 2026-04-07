using AuthComponent.Shared.DTOs;
using AuthComponent.Shared.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AuthComponent.Core.Interfaces.Services;

namespace AuthComponent.Api.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class AccesoController (
        IAccesoService _service,
        ILogger<AccesoController> logger
    ) : ControllerBase
    {
        [Authorize]
        [HttpPost("CrearAccesso")]
        public async Task<ActionResult<GeneralResponse<string>>> CreateAccess(CrearAccesoRequest req)
        {
            try
            {
                return await _service.CreateAccessAsync(req);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "[AccesoController:CreateAccess]");
                return GeneralResponse<string>.Failure(DiccionarioMensajes.GE.ServerError);
            }
        }

        [HttpPost("IniciarSession")]
        public async Task<ActionResult<GeneralResponse<IniciarSesionResponse>>> Login(IniciarSesionRequest req)
        {
            try
            {
                var origin = Request.Headers.Origin.ToString();

                return await _service.LoginAsync(req, origin);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "[AccesoController:Login]");
                return GeneralResponse<IniciarSesionResponse>.Failure(DiccionarioMensajes.GE.ServerError);
            }
        }

        [HttpPost("RefrescarSesion")]
        public async Task<ActionResult<GeneralResponse<RefrescarSesionResponse>>> RedirectValidate(RefrescarSesionRequest req)
        {
            try
            {
                return await _service.RefrescarSesionAsync(req);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "[AccesoController:RefrescarSesion]");
                return GeneralResponse<RefrescarSesionResponse>.Failure(DiccionarioMensajes.GE.ServerError);
            }
        }

        [HttpPost("ValidarAccion")]
        public async Task<ActionResult<GeneralResponse<ValidarAccionResponse>>> AccionValidate(ValidarAccionRequest req)
        {
            try
            {
                var origin = Request.Headers.Origin.ToString();

                return await _service.AccionValidateAsync(req, origin);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "[AccesoController:AccionValidate]");
                return GeneralResponse<ValidarAccionResponse>.Failure(DiccionarioMensajes.GE.ServerError);
            }
        }

        [HttpPost("ValidarRedirect")]
        public async Task<ActionResult<GeneralResponse<bool>>> RedirectValidate(ValidarRedirectRequest req)
        {
            try
            {
                return await _service.RedirectlientValidateAsync(req);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "[AccesoController:RedirectValidate]");
                return GeneralResponse<bool>.Failure(DiccionarioMensajes.GE.ServerError);
            }
        }
    }
}
