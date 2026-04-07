using AuthComponent.Shared.DTOs;
using AuthComponent.Shared.Models.Log;
using AuthComponent.Shared.Models.Relacion;
using AuthComponent.Shared.Models.Seguridad;

namespace AuthComponent.Core.Interfaces.Repositories
{
    public interface IAccesoRepository
    {
        Task<int> GetCachedAccessSessionsAsync(int accesoId);

        Task<Accesos?> GetByPublicIdAsync(Guid publicId);

        Task<Accesos?> GetByPublicIdStringAsync(string publicId);

        Task<Sesiones?> GetSesionActivaAsync(int accesoId, string fingerprint);

        Task<Sesiones?> GetSesionConAccesoAsync(int sesionId, int accesoId, string nonce);

        Task<List<PermisosResponse>> GetPermisosAsync(int accesoId);

        Task<AccesoComponente?> GetPermisoAsync(int accesoId, string widgetClave);

        Task<bool> TienePermisoAsync(int accesoId, string widgetClave);

        Task AddSesionAsync(Sesiones sesion);

        Task UpdateSesionAsync(Sesiones sesion);

        Task SaveAccessAsync(Accesos acceso);

        Task SaveAccesoComponentesAsync(List<AccesoComponente> permisos);

        Task SaveLogAsync(AccesosLog log);

        Task SaveChangesAsync();
    }
}