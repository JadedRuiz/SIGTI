using AuthComponent.Shared.DTOs;
using AuthComponent.Shared.Models.Seguridad;

namespace AuthComponent.Core.Interfaces.Services
{
    public interface IUserService
    {
        //Task<Usuarios> GetUserIdAsync(int userId);
        //Task<List<MenuDto>> GetMenuByUserId(Usuarios userId);
        Task<GeneralResponse<string>> CreateUserAsync(UserDto.RegisterRequest request);
        //Task<GeneralResponse<string>> UpdateUserAsync(UserDto.UpdateRequest request);
        //Task<GeneralResponse<string>> UpdateUserPlataformAsync(UserDto.UserPlataformRequest request);
    }
}
