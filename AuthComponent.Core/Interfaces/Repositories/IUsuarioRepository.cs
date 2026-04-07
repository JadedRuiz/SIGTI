using AuthComponent.Shared.Models.Seguridad;

namespace AuthComponent.Core.Interfaces.Repositories
{
    public interface IUsuarioRepository
    {
        Task<Usuarios?> GetUserByEmailAsync(string Email);
        Task<Usuarios?> GetUserByUsernameAsync(string Username);
        Task<UsuarioSesion?> GetSesionUserMultifactorByNonce(Guid Nonce);
        Task<UsuarioSesion?> GetSesionUserIncludesByNoceAsync(Guid Nonce);
        Task<UsuarioSesion?> GetSesionUserIncludeUserByNoceAsync(Guid Nonce);
        Task<UsuarioSesion?> ExisteUsuarioSesionAsync(string Email, int PlataformaId);
        Task AddSesionUserAsync(UsuarioSesion UsuarioSesion);
        Task AddUserAsync(Usuarios User);
        Task SaveChangesAsync();
    }
}
