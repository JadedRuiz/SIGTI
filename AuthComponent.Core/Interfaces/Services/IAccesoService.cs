using AuthComponent.Shared.DTOs;

namespace AuthComponent.Core.Interfaces.Services
{
    public interface IAccesoService
    {
        public Task<GeneralResponse<string>> CreateAccessAsync(CrearAccesoRequest req);
        public Task<GeneralResponse<IniciarSesionResponse>> LoginAsync(IniciarSesionRequest req, string origin);
        public Task<GeneralResponse<ValidarAccionResponse>> AccionValidateAsync(ValidarAccionRequest req, string origin);
        public Task<GeneralResponse<bool>> RedirectlientValidateAsync(ValidarRedirectRequest req);
        public Task<GeneralResponse<RefrescarSesionResponse>> RefrescarSesionAsync(RefrescarSesionRequest req);
    }
}
