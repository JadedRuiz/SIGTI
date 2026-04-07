using AuthComponent.Admin.Core.Interfaces;
using AuthComponent.Shared.Constants;
using AuthComponent.Shared.DTOs;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace AuthComponent.Admin.Core.Services
{
    public class FileExplorerService : IFileExplorerService
    {
        private readonly HttpClient _httpClient;

        public FileExplorerService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // ─── Carpetas ─────────────────────────────────────────────────────────────

        public async Task<GeneralResponse<CarpetaDto>> GetCarpetasRaizAsync(int? plataformaId, bool soloPublicas)
        {
            try
            {
                int iPlataforma = plataformaId ?? 0;
                var response = await _httpClient.GetAsync($"Archivo/ObtenerCarpetaRaiz/{iPlataforma}/{soloPublicas}");
                var result = await response.Content.ReadFromJsonAsync<GeneralResponse<CarpetaDto>>();

                if (response != null && response.IsSuccessStatusCode)
                {
                    if (result != null)
                        return result;
                }
                return null;
            }
            catch { return GeneralResponse<CarpetaDto>.Failure(DiccionarioMensajes.GE.ServerError); }
        }

        public async Task<GeneralResponse<CarpetaDto>> GetContenidoCarpetaAsync(int carpetaId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"Archivo/ObtenerContenidoCarpeta/{carpetaId}");
                var result = await response.Content.ReadFromJsonAsync<GeneralResponse<CarpetaDto>>();

                if (response != null && response.IsSuccessStatusCode)
                {
                    if (result != null)
                        return result;
                }
                return null;
            }
            catch { return GeneralResponse<CarpetaDto>.Failure(DiccionarioMensajes.GE.ServerError); }
        }

        public async Task<GeneralResponse<CarpetaDto>> CrearCarpetaAsync(CrearCarpetaDto dto)
        {
            try
            {
                var http = await _httpClient.PostAsJsonAsync("FileExplorer/carpetas", dto);
                var result = await http.Content.ReadFromJsonAsync<GeneralResponse<CarpetaDto>>();
                return result ?? GeneralResponse<CarpetaDto>.Failure(DiccionarioMensajes.GE.ServerError);
            }
            catch { return GeneralResponse<CarpetaDto>.Failure(DiccionarioMensajes.GE.ServerError); }
        }

        public async Task<GeneralResponse<string>> EliminarCarpetaAsync(EliminarCarpetaDto dto)
        {
            try
            {
                var http = await _httpClient.PostAsJsonAsync("FileExplorer/carpetas/eliminar", dto);
                var result = await http.Content.ReadFromJsonAsync<GeneralResponse<string>>();
                return result ?? GeneralResponse<string>.Failure(DiccionarioMensajes.GE.ServerError);
            }
            catch { return GeneralResponse<string>.Failure(DiccionarioMensajes.GE.ServerError); }
        }

        // ─── Archivos ─────────────────────────────────────────────────────────────

        public async Task<GeneralResponse<ArchivoExplorerDto>> SubirArchivoAsync(SubirArchivoDto dto)
        {
            try
            {
                var http = await _httpClient.PostAsJsonAsync("FileExplorer/archivos/subir", dto);
                var result = await http.Content.ReadFromJsonAsync<GeneralResponse<ArchivoExplorerDto>>();
                return result ?? GeneralResponse<ArchivoExplorerDto>.Failure(DiccionarioMensajes.GE.ServerError);
            }
            catch { return GeneralResponse<ArchivoExplorerDto>.Failure(DiccionarioMensajes.GE.ServerError); }
        }

        public async Task<GeneralResponse<string>> EliminarArchivoAsync(EliminarArchivoDto dto)
        {
            try
            {
                var http = await _httpClient.PostAsJsonAsync("FileExplorer/archivos/eliminar", dto);
                var result = await http.Content.ReadFromJsonAsync<GeneralResponse<string>>();
                return result ?? GeneralResponse<string>.Failure(DiccionarioMensajes.GE.ServerError);
            }
            catch { return GeneralResponse<string>.Failure(DiccionarioMensajes.GE.ServerError); }
        }

        // ─── URLs ─────────────────────────────────────────────────────────────────
        public Task<GeneralResponse<UrlGeneradaDto>> GenerarUrlAsync(CrearUrlDto dto)
        {
            throw new System.NotImplementedException();
        }
    }
}