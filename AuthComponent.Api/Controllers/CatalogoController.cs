using AuthComponent.Core.Interfaces;
using AuthComponent.Shared.Constants;
using AuthComponent.Shared.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthComponent.Api.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class CatalogoController(
            ICatologoService catalogoService,
            ILogger<CatalogoController> loggger
    ) : ControllerBase
    {
        [HttpGet("Ambientes")]
        public async Task<ActionResult<GeneralResponse<CatResult>>> Ambientes()
        {
            try
            {
                return await catalogoService.GetAmbientesAsync();
            }
            catch (Exception ex)
            {
                loggger.LogError(ex, "[CatalogoController:Ambientes] Error");
                return StatusCode(500, GeneralResponse<CatResult>.Failure(DiccionarioMensajes.GE.ServerError));
            }
        }

        [HttpGet("EstatusPlat")]
        public async Task<ActionResult<GeneralResponse<CatResult>>> EstatusPlat()
        {
            try
            {
                return await catalogoService.GetEstatusPlatAsync();
            }
            catch (Exception ex)
            {
                loggger.LogError(ex, "[CatalogoController:EstatusPlat] Error");
                return StatusCode(500, GeneralResponse<CatResult>.Failure(DiccionarioMensajes.GE.ServerError));
            }
        }

        [HttpGet("ComboLenguajes")]
        public async Task<ActionResult<GeneralResponse<CatResult>>> ComboLenguajes()
        {
            try
            {
                return await catalogoService.GetComboLenguajesAsync();
            }
            catch (Exception ex)
            {
                loggger.LogError(ex, "[CatalogoController:ComboLenguajes] Error");
                return StatusCode(500, GeneralResponse<CatResult>.Failure(DiccionarioMensajes.GE.ServerError));
            }
        }

        [HttpGet("CatLenguajes")]
        public async Task<ActionResult<GeneralResponse<CatResult<LenguajeDto>>>> CatLenguajes()
        {
            try
            {
                return await catalogoService.GetCatLenguajesAsync();
            }
            catch (Exception ex)
            {
                loggger.LogError(ex, "[CatalogoController:CatLenguajes] Error");
                return StatusCode(500, GeneralResponse<CatResult>.Failure(DiccionarioMensajes.GE.ServerError));
            }
        }

        [Authorize]
        [HttpPost("NuevoLenguaje")]
        public async Task<ActionResult<GeneralResponse<LenguajeDto>>> NuevoLenguaje([FromBody] NuevoLenguajeRequest request)
        {
            try
            {
                return await catalogoService.NuevoLenguaje(request);
            } catch(Exception ex)
            {
                loggger.LogError(ex, "[CatalogoController:NuevoLenguaje] Error");
                return StatusCode(500,GeneralResponse<LenguajeDto>.Failure(DiccionarioMensajes.GE.ServerError));
            }
        }
    }
}
