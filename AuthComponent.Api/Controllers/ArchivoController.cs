using AuthComponent.Core.Clases.Dto;
using AuthComponent.Core.Interfaces.Services;
using AuthComponent.Core.Services;
using AuthComponent.Shared.Constants;
using AuthComponent.Shared.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthComponent.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/v1/[controller]")]
    public class ArchivoController(
            IArchivoService archivoService,
            ILogger<CatalogoController> loggger
    ) : ControllerBase
    {
        [HttpGet("ObtenerCarpetaRaiz/{PlataformaId}/{Publico}")]
        public async Task<ActionResult<GeneralResponse<CarpetaDto>>> GetRootFolder(int PlataformaId, string Publico)
        {
            try
            {
                return await archivoService.GetRootFolderAsync(PlataformaId, Publico == "1" ? true : false);
            }
            catch (Exception ex)
            {
                loggger.LogError(ex, "[CatalogoController:GetRootFolder");
                return StatusCode(500, GeneralResponse<CarpetaDto>.Failure(DiccionarioMensajes.GE.ServerError));
            }
        }

        [HttpGet("ObtenerContenidoCarpeta/{CarpetaId}")]
        public async Task<ActionResult<GeneralResponse<CarpetaDto>>> GetFolderContent(int CarpetaId)
        {
            try
            {
                return await archivoService.GetFolderContentAsync(CarpetaId);
            }
            catch (Exception ex)
            {
                loggger.LogError(ex, "[CatalogoController:GetFolderContent");
                return StatusCode(500, GeneralResponse<CarpetaDto>.Failure(DiccionarioMensajes.GE.ServerError));
            }
        }

        [HttpPost("CrearCarpeta")]
        public async Task<ActionResult<GeneralResponse<CarpetaDto>>> CreateFolder([FromBody] CrearCarpetaDto request)
        {
            try
            {
                return await archivoService.CreateFolderAsync(request);
            }
            catch (Exception ex)
            {
                loggger.LogError(ex, "[CatalogoController:UploadFile");
                return StatusCode(500, GeneralResponse<CarpetaDto>.Failure(DiccionarioMensajes.GE.ServerError));
            }
        }


        [HttpPost("SubirArchivo")]
        public async Task<ActionResult<GeneralResponse<ArchivoExplorerDto>>> UploadFile([FromForm] UploadRequest request)
        {
            try
            {
                using var ms = new MemoryStream();
                await request.Archivo.CopyToAsync(ms);

                var dto = new SubirArchivoDto
                {
                    CarpetaId = request.CarpetaId,
                    Nombre = request.Archivo.FileName,
                    Tamaño = request.Archivo.Length,
                    Contenido = ms.ToArray()
                };

                return await archivoService.UploadFileAsync(dto);

            }
            catch (Exception ex)
            {
                loggger.LogError(ex, "[CatalogoController:UploadFile");
                return StatusCode(500, GeneralResponse<ArchivoExplorerDto>.Failure(DiccionarioMensajes.GE.ServerError));
            }
            
        }


        [HttpPost("CrearUrlArchivo")]
        public async Task<ActionResult<GeneralResponse<object>>> CreateUrl([FromBody] CrearUrlDto request)
        {
            try 
            {
                return await archivoService.CreateUrlAsync(request);
            }
            catch (Exception ex)
            {
                loggger.LogError(ex, "[CatalogoController:CreateUrl");
                return StatusCode(500, GeneralResponse<ArchivoExplorerDto>.Failure(DiccionarioMensajes.GE.ServerError));
            }
        }
    }
}
