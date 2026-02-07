using AuthComponent.Shared.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AuthComponent.Admin.Core.Interfaces
{
    public interface ICatalogoService
    {
        public Task<List<ComboBox>?> GetCatalogoComboAsync(string catalogo);
        public Task<List<LenguajeDto>?> GetCatLenguajesAsync();
        public Task<LenguajeDto> NuevoLenguaje(NuevoLenguajeRequest request);
    }
}
