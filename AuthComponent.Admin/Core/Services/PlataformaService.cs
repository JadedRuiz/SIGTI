using AuthComponent.Admin.Core.Interfaces;
using AuthComponent.Shared.DTOs;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace AuthComponent.Admin.Core.Services
{
    public class PlataformaService : IPlataformaService
    {
        private readonly HttpClient _httpClient;

        public PlataformaService(HttpClient httpClient)
        {
            this._httpClient = httpClient;
        }

        public async Task<PagedResult<PlataformasDto?>> GetPlataformasAsync(PlataformasRequest request)
        {
            var response = await _httpClient.PostAsJsonAsync("Plataforma/Plataformas", request);

            var result = await response.Content.ReadFromJsonAsync<GeneralResponse<PagedResult<PlataformasDto>>>();

            if (response.IsSuccessStatusCode && result != null && result.Success)
            {
                return result.Data;
            }

            return null;
        }
    }
}
