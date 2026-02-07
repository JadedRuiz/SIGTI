using AuthComponent.Core.Data;
using AuthComponent.Core.Interfaces;
using AuthComponent.Shared.Models;
using AuthComponent.Shared.DTOs;
using Microsoft.EntityFrameworkCore;
namespace AuthComponent.Core.Services
{
    public class UserService(
        AppDbContext _context
    ) : IUserService
    {
        public async Task<Usuarios> GetUserIdAsync(int userId)
        {
            try
            {
                Usuarios usuario = await _context.Usuarios.FirstOrDefaultAsync(x => x.Id == userId);

                return usuario;
            } catch
            {
                throw;
            }
        }

        public Task<List<MenuDto>> GetMenuByUserId(int userId)
        {
            var menu = new List<MenuDto>
            {
                new MenuDto
                {
                    Title= "Plataformas",
                    Tag= "PlataformasPage",
                    Icon= "\uE7F4",
                    SubMenu =
                    {
                        new MenuDto
                        {
                            Image = "ms-appx:///Assets/Icons/plataforma_int_ico.png",
                            Title = "Plataformas Internas",
                            Tag = "PlataformasIntPage",
                            Description = "Muestra la información principal de todas las plataformas internas dadas de alta."
                        },
                        new MenuDto
                        {
                            Image = "ms-appx:///Assets/Icons/plataforma_auth_ico.png",
                            Title = "Plataformas de Auntenticación",
                            Tag = "PlataformasAuthPage",
                            Description = "Muestra la información principal de todas las plataformas de auntenticación dadas de alta."
                        }
                    }
                },
                new MenuDto
                {
                    Title= "Archivos",
                    Tag= "ArchivosPage",
                    Icon= "\uEC50"
                }
            };

            return Task.FromResult(menu);
        }
    }
}
