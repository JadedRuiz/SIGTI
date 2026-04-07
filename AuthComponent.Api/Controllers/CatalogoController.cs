using AuthComponent.Core.Interfaces.Services;
using AuthComponent.Shared.Constants;
using AuthComponent.Shared.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthComponent.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/v1/[controller]")]
    public class CatalogoController(
            ICatologoService catalogoService,
            ILogger<CatalogoController> loggger
    ) : ControllerBase
    {
        [HttpPost("ObtenerCatalogo")]
        public async Task<ActionResult<GeneralResponse<CatalogoResponseDto>>> GetCatologo([FromBody] CatalogosRequestDto requestDto)
        {
            try
            {
                return await catalogoService.GetCatalogoAsync(requestDto);
            }
            catch (Exception ex)
            {
                loggger.LogError(ex, "[CatalogoController:ObtenerCatalogo");
                return StatusCode(500, GeneralResponse<CatalogoResponseDto>.Failure(DiccionarioMensajes.GE.ServerError));
            }
        }

        [HttpPost("GuardarCatalogo")]
        public async Task<ActionResult<GeneralResponse<string>>> SaveCatalogo([FromBody] CatalogoRequestDto requestDto)
        {
            try
            {
                return await catalogoService.SaveCatalogoAsync(requestDto);
            }
            catch (Exception ex)
            {
                loggger.LogError(ex, "[CatalogoController:SaveCatalogo");
                return StatusCode(500, GeneralResponse<string>.Failure(DiccionarioMensajes.GE.ServerError));
            }
        }

        [HttpGet("ObtenerCatalogoCombo/{catalogo}/{tipo?}")]
        public async Task<ActionResult<GeneralResponse<object>>> GetCatalogoCombo(string catalogo, string? tipo = null)
        {
            try
            {
                return await catalogoService.GetCatalogoComboAsync(catalogo, tipo);
            }
            catch (Exception ex)
            {
                loggger.LogError(ex, "[CatalogoController:Ambientes] Error");
                return StatusCode(500, GeneralResponse<object>.Failure(DiccionarioMensajes.GE.ServerError));
            }
        }

    }
}
