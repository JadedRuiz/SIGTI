using AuthComponent.Core.Interfaces;
using AuthComponent.Shared.Models;
using AuthComponent.Shared.Constants;
using AuthComponent.Shared.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AuthComponent.Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/v1/[controller]")]
    public class UserController(IUserService userService, ILogger<UserController> logger) : ControllerBase
    {
        [HttpGet("Me")]
        public async Task<ActionResult<GeneralResponse<UserInfoDto>>> GetUserInfo()
        {
            try
            {
                // 1. Recuperamos el Id del Usuario mediante el Token Autorizado
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

                if (userIdClaim == null)
                    return Unauthorized(new { message = DiccionarioMensajes.GE.NoAutorizado.Message });

                int userId = int.Parse(userIdClaim.Value);

                // 2. Recuperamos de base de datos su informacion
                Usuarios usuario = await userService.GetUserIdAsync(userId);

                if(usuario == null)
                    return NotFound(new { message = DiccionarioMensajes.AUTH.UsuarioNoExiste });

                // 3. Recuperamos el Menu
                List<MenuDto> menu = await userService.GetMenuByUserId(userId);

                return GeneralResponse<UserInfoDto>.Ok(new UserInfoDto
                {
                    Nombre = string.Concat(usuario.Nombres, " ", usuario.ApellidoPaterno, " ", usuario.ApellidoMaterno),
                    Roles = new List<string> {"Administrador"},
                    Menu = menu,

                });
            }
            catch (Exception ex)
            {
                logger.LogError("[UsuarioController:GetUserInfo] Error:", ex);
                return StatusCode(500, GeneralResponse<UserInfoDto>.Failure(DiccionarioMensajes.GE.ServerError));
            }
        }
    }
}
