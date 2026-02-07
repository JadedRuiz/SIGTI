using AuthComponent.Admin.Core.Interfaces;
using AuthComponent.Shared.DTOs;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace AuthComponent.Admin.Core.Services
{
    public class CatalogoService : ICatalogoService
    {
        private readonly HttpClient _httpClient;

        public CatalogoService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<ComboBox>?> GetCatalogoComboAsync(string catalogo)
        {
            try
            {
                var response = await _httpClient.GetAsync($"Catalogo/Combo{catalogo}");
                var result = await response.Content.ReadFromJsonAsync<GeneralResponse<CatResult>>();

                if(response.IsSuccessStatusCode && result != null && result.Success)
                {
                    return result?.Data?.Data;
                }
                
                return null;
            } catch
            {
                throw;
            }
        }

        public async Task<List<LenguajeDto>?> GetCatLenguajesAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("Catalogo/CatLenguajes");
                var result = await response.Content.ReadFromJsonAsync<GeneralResponse<CatResult<LenguajeDto>>>();

                if (response.IsSuccessStatusCode && result != null && result.Success)
                {
                    return result?.Data?.Data;
                }

                return null;
            }
            catch
            {
                throw;
            }
        }

        public async Task<LenguajeDto> NuevoLenguaje(NuevoLenguajeRequest request)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("Catalogo/NuevoLenguaje", request);
                var result = await response.Content.ReadFromJsonAsync<GeneralResponse<LenguajeDto>>();

                if (response.IsSuccessStatusCode && result != null && result.Success)
                {
                    return result.Data;
                }

                return null;
            }
            catch
            {
                throw;
            }
        }
    }
}
