using AuthComponent.Admin.Core.Interfaces;
using AuthComponent.Shared.DTOs;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System;
using System.Collections.ObjectModel;
using AuthComponent.Shared.Constants;

namespace AuthComponent.Admin.Core.Services
{
    public class CatalogoService : ICatalogoService
    {
        private readonly HttpClient _httpClient;

        public CatalogoService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<CatalogoResponseDto?> GetCatalogoAsync(CatalogosRequestDto requestDto)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("Catalogo/ObtenerCatalogo", requestDto);
                var result = await response.Content.ReadFromJsonAsync<GeneralResponse<CatalogoResponseDto>>();

                if (response != null && response.IsSuccessStatusCode)
                {
                    if (result != null && result.Success)
                        return result.Data;
                }
                return null;
            }
            catch
            {
                throw;
            }
        }

        public async Task<GeneralResponse<string>> SaveCatalogoAsync(CatalogoRequestDto requestDto)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("Catalogo/GuardarCatalogo", requestDto);
                var result = await response.Content.ReadFromJsonAsync<GeneralResponse<string>>();

                if (response != null && response.IsSuccessStatusCode)
                {
                    if(result != null)
                    {
                        return result;
                    }
                }
                return GeneralResponse<string>.Failure(DiccionarioMensajes.GE.BDError);
            } catch
            {
                return GeneralResponse<string>.Failure(DiccionarioMensajes.GE.ServerError);
            }            
        }

        public async Task<GeneralResponse<object>> GetCatalogoComboAsync(string catalogo, string? tipo = null)
        {
            try
            {
                var tipoUrl = string.IsNullOrEmpty(tipo) ? "" : $"/{tipo}";
                var url = $"Catalogo/{catalogo}{tipoUrl}";
                var response = await _httpClient.GetAsync(url);
                var result = await response.Content.ReadFromJsonAsync<GeneralResponse<object>>();

                if (response != null && response.IsSuccessStatusCode)
                {
                    if (result != null)
                    {
                        return result;
                    }
                }
                return GeneralResponse<object>.Failure(DiccionarioMensajes.GE.BDError);
            }
            catch
            {
                return GeneralResponse<object>.Failure(DiccionarioMensajes.GE.ServerError);
            }
        }
    }
}
