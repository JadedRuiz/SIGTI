using AuthComponent.Core.Interfaces;
using AuthComponent.Shared.Constants;
using AuthComponent.Shared.DTOs;
using Azure.Core;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AuthComponent.Api.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class AuthController(IAuthService authService, ILogger<AuthController> logger) : ControllerBase
    {
        [HttpPost("Login")]
        public async Task<ActionResult<GeneralResponse<LoginDto>>> Login([FromBody] AuthComponent.Shared.DTOs.LoginRequest request)
        {
            try
            {
                // 1. Validamos los permisos de la Plataforma
                if (!await authService.ValidarPermisosAsync(request.AppKey, (int)request.PlatAuthId))
                    return StatusCode(403, GeneralResponse<LoginDto>.Failure(DiccionarioMensajes.AUTH.PlataformaSinPermiso));

                // 2. Iniciamos sesión
                var loginResult = await authService.LoginAsync(request);

                // 3. Validamos resultado exitoso
                if (!loginResult.Success)
                {
                    return BadRequest(loginResult);
                }

                // 4. Retornamos el respuesta positiva
                return Ok(loginResult);

            } catch(Exception ex)
            {
                logger.LogError(ex, "[AuthController:Login] Error:", request.Usuario);
                return StatusCode(500, GeneralResponse<LoginDto>.Failure(DiccionarioMensajes.GE.ServerError));
            }
        }


        [HttpPost("ValidarToken")]
        public async Task<ActionResult<SeguridadResponseDto>> ValidateToken([FromBody] ValidateTokenRequest request)
        {
            return new SeguridadResponseDto
            {
                Respuesta = "Exito",
                lError = false
            };
        }

        [HttpPost("GenerarSesionMultifactor")]
        public async Task<GeneralResponse<GenerarAccesoMultifactorResponse>> MultifactorSessionGenerate(GenenerarAccesoMultifactorRequest request)
        {
            try
            {
                var origin = Request.Headers.Origin.ToString();
                return await authService.MultifactorSessionGenerateAsync(request, origin);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "[AuthController:MultifactorSessionGenerate] Error");
                return GeneralResponse<GenerarAccesoMultifactorResponse>.Failure(DiccionarioMensajes.GE.ServerError);
            }
        }

        [HttpPost("ValidarSessionMultifactor")]
        public async Task<GeneralResponse<bool>> ValidateMfaToken(ValidateMfaTokenRequest request)
        {
            try
            {
                return await authService.ValidateMfaTokenAsync(request.token);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "[AuthController:ValidateMfaToken] Error");
                return GeneralResponse<bool>.Failure(DiccionarioMensajes.GE.ServerError);
            }
        }
    }
}
