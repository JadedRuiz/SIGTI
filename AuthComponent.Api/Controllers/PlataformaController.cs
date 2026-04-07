
using AuthComponent.Shared.DTOs;
using AuthComponent.Shared.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AuthComponent.Shared.Models;
using AuthComponent.Core.Interfaces.Services;

namespace AuthComponent.Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/v1/[controller]")]
    public class PlataformaController (IPlataformaService plataformaService, ILogger<PlataformaController> logger) : ControllerBase
    {
        [HttpPost("Plataformas")]
        public async Task<ActionResult<GeneralResponse<PagedResult<PlataformasDto>>>> Plataformas([FromBody] PlataformasRequest request)
        {
            try
            {
                // 1. Recuperamos las plataformas paginadas con o sin filtros
                return await plataformaService.GetPlataformasAsync(request);
            } catch(Exception ex)
            {
                logger.LogError(ex, "[PlataformaController:Plataformas] Error");
                return StatusCode(500, GeneralResponse<List<PlataformasDto>>.Failure(DiccionarioMensajes.GE.ServerError));
            }
        }

        [HttpPost("NuevaPlataforma")]
        public async Task<ActionResult<GeneralResponse<string>>> NuevaPlataforma([FromBody] NuevaPlataformaRequest request)
        {
            try
            {
               // 1. Mandamos a guardar la nueva plataforma
                return await plataformaService.NuevaPlataformaAsync(request);
            } catch(Exception ex)
            {
                logger.LogError(ex, "[PlataformaController:NuevaPlataforma] Error");
                return StatusCode(500, GeneralResponse<string>.Failure(DiccionarioMensajes.GE.ServerError));
            }
        }
    }
}
