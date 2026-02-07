using AuthComponent.Shared.DTOs;
using AuthComponent.Shared.Models;

namespace AuthComponent.Core.Interfaces
{
    public interface IUserService
    {
        Task<Usuarios> GetUserIdAsync(int userId);
        Task<List<MenuDto>> GetMenuByUserId(int userId);
    }
}
