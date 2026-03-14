using AuthComponent.Shared.DTOs;
using System.Threading.Tasks;

namespace AuthComponent.Admin.Core.Interfaces
{
    public interface ICatalogoService
    {
        public Task<CatalogoResponseDto> GetCatalogoAsync(CatalogosRequestDto requestDto);
        public Task<GeneralResponse<string>> SaveCatalogoAsync(CatalogoRequestDto requestDto);
        public Task<GeneralResponse<object>> GetCatalogoComboAsync(string catalogo, string? tipo = null);
    }
}
