using AuthComponent.Shared.DTOs;
using AuthComponent.Shared.Models;

namespace AuthComponent.Core.Interfaces
{
    public interface ICatologoService
    {
        public Task<GeneralResponse<CatResult>> GetAmbientesAsync();
        public Task<GeneralResponse<CatResult>> GetComboLenguajesAsync();
        public Task<GeneralResponse<CatResult<LenguajeDto>>> GetCatLenguajesAsync();
        public Task<GeneralResponse<LenguajeDto>> NuevoLenguaje(NuevoLenguajeRequest request);
        public Task<GeneralResponse<CatResult>> GetEstatusPlatAsync();
    }
}
