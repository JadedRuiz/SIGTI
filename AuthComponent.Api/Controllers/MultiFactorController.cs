using AuthComponent.Core.Interfaces.Services;
using AuthComponent.Core.Services;
using AuthComponent.Shared.Constants;
using AuthComponent.Shared.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AuthComponent.Api.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class MultiFactorController (
        IMultiFactorService _mlfService
    ) : ControllerBase
    {

        [HttpPost("GenerarSesionMultifactor")]
        public async Task<GeneralResponse<GenerarAccesoMultifactorResponse>> MultifactorSessionGenerate(GenenerarAccesoMultifactorRequest request)
        {
            var origin = Request.Headers.Origin.ToString();
            return await _mlfService.MultifactorSessionGenerateAsync(request, origin);
            
        }

        [HttpPost("ValidarSessionMultifactor")]
        public async Task<GeneralResponse<bool>> ValidateMfaToken(ValidateMfaTokenRequest request)
        {
            return await _mlfService.ValidateMfaTokenAsync(request.token);
        }

        [HttpPost("Obtener2FADisponibles")]
        public async Task<ActionResult<GeneralResponse<List<string>>>> Obtener2FADisponibles(Obtener2FAHabilitadosRequest req)
        {
            return await _mlfService.Get2FAsEnablesAsync(req);
        }

        [HttpPost("ObtenerDatosSesion")]
        public async Task<ActionResult<GeneralResponse<ObtenerDatosSesionResponse>>> ObtenerDatosSesion(ObtenerDatosSesionRequest req)
        {
            return await _mlfService.GetAccessDataAsync(req);
        }
    }
}
