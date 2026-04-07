using AuthComponent.Shared.DTOs;

namespace AuthComponent.Core.Interfaces
{
    public interface IMultiFactorService
    {
        public Task<GeneralResponse<List<string>>> Get2FAsEnablesAsync(Obtener2FAHabilitadosRequest request);
        public Task<GeneralResponse<ObtenerDatosSesionResponse>> GetAccessDataAsync(ObtenerDatosSesionRequest request);

        public Task<GeneralResponse<bool>> ChallengeGenerateAsync(GenerarDesafio2FA request);
    }
}
