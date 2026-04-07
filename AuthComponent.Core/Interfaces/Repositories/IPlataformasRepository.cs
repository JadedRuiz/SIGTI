using AuthComponent.Shared.Models.Informacion;

namespace AuthComponent.Core.Interfaces.Repositories
{
    public interface IPlataformasRepository
    {
        Task<Plataformas?> GetPlataformByAppKey(string AppKey);
        Task<Plataformas?> GetPlataformIncludePlatformAuthByAppKey(string AppKey);
        Task<bool> ValidatePermisosByPlataformAuthIdAsync(int PlataformaAuthId, string AppKey);
    }
}
