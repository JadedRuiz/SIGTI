using AuthComponent.Core.Interfaces;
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
