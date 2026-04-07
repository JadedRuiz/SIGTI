using AuthComponent.Shared.DTOs;
using AuthComponent.Shared.Models;
using System.Collections.ObjectModel;

namespace AuthComponent.Core.Interfaces.Services
{
    public interface ICatologoService
    {
        public Task<GeneralResponse<CatalogoResponseDto>> GetCatalogoAsync(CatalogosRequestDto requestDto); 
        public Task<GeneralResponse<string>> SaveCatalogoAsync(CatalogoRequestDto requestDto);
        public Task<GeneralResponse<object>> GetCatalogoComboAsync(string catalogo, string tipo);
    }
}
