using AuthComponent.Shared.Constants;
using AuthComponent.Shared.DTOs;
using Microsoft.AspNetCore.Mvc;
using AuthComponent.Core.Interfaces.Services;

namespace AuthComponent.Api.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class UserController(
        IUserService _service, 
        ILogger<UserController> logger
    ) : ControllerBase
    {

        //[Authorize]
        //[HttpGet("Me")]
        //public async Task<ActionResult<GeneralResponse<UserDto>>> GetUserInfo()
        //{
        //    try
        //    {
        //        // 1. Recuperamos el Id del Usuario mediante el Token Autorizado
        //        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

        //        if (userIdClaim == null)
        //            return Unauthorized(new { message = DiccionarioMensajes.GE.NoAutorizado.Message });

        //        int userId = int.Parse(userIdClaim.Value);

        //        // 2. Recuperamos de base de datos su informacion
        //        Usuarios usuario = await userService.GetUserIdAsync(userId);

        //        if (usuario == null)
        //            return NotFound(new { message = DiccionarioMensajes.AUTH.UsuarioNoExiste });

        //        // 3. Recuperamos el Menu
        //        List<MenuDto> menu = await userService.GetMenuByUserId(usuario);

        //        return GeneralResponse<UserDto>.Ok(new UserDto
        //        {
        //            Nombre = string.Concat(usuario.Nombres, " ", usuario.ApellidoPaterno, " ", usuario.ApellidoMaterno),
        //            Correo = usuario.Correo,
        //            Permisos = new List<string> { "Administrador" },
        //            Menu = menu,

        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        logger.LogError("[UsuarioController:GetUserInfo] Error:", ex);
        //        return StatusCode(500, GeneralResponse<UserDto>.Failure(DiccionarioMensajes.GE.ServerError));
        //    }
        //}

        [HttpPost("Register")]
        public async Task<ActionResult<GeneralResponse<string>>> Create([FromBody] UserDto.RegisterRequest request)
        {
            try
            {
                // 1. Mandamos a crear al usuario
                return await _service.CreateUserAsync(request);
            }
            catch (Exception ex)
            {
                logger.LogError("[UsuarioController:Create] Error:", ex);
                return StatusCode(500, GeneralResponse<string>.Failure(DiccionarioMensajes.GE.ServerError));
            }
        }

        //[Authorize]
        //[HttpPut("Update")]
        //public async Task<ActionResult<GeneralResponse<string>>> Update([FromBody] UserDto.UpdateRequest request)
        //{
        //    try
        //    {
        //        // 1. Mandamos a actualizar al usuario
        //        return await userService.UpdateUserAsync(request);
        //    }
        //    catch (Exception ex)
        //    {
        //        logger.LogError("[UsuarioController:Update] Error:", ex);
        //        return StatusCode(500, GeneralResponse<string>.Failure(DiccionarioMensajes.GE.ServerError));
        //    }
        //}

        //[Authorize]
        //[HttpPut("UpdatePlataform")]
        //public async Task<ActionResult<GeneralResponse<string>>> UpdatePlataform([FromBody] UserDto.UserPlataformRequest request)
        //{
        //    try
        //    {
        //        // 1. Mandamos a actualizar la plataforma del usuario
        //        return await userService.UpdateUserPlataformAsync(request);
        //    }
        //    catch (Exception ex)
        //    {
        //        logger.LogError("[UsuarioController:UpdatePlataform] Error:", ex);
        //        return StatusCode(500, GeneralResponse<string>.Failure(DiccionarioMensajes.GE.ServerError));
        //    }
        //}
    }
}
