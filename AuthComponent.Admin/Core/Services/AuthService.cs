using AuthComponent.Admin.Core.Guard;
using AuthComponent.Admin.Core.Interfaces;
using AuthComponent.Shared.Constants;
using AuthComponent.Shared.DTOs;
using Microsoft.Extensions.Configuration;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace AuthComponent.Admin.Core.Services
{
    public class AuthService : IAuthService
    {
        private readonly HttpClient _httpClient;

        public AuthService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
        }

        public async Task<(bool Success, string Message)> LoginAsync(LoginRequest credenciales)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("Auth/Login", credenciales);

                // Intentamos leer la respuesta general independientemente del status code
                // para obtener el mensaje que envía el Backend (ej. "Contraseña incorrecta")
                var result = await response.Content.ReadFromJsonAsync<GeneralResponse<LoginDto>>();

                if (response.IsSuccessStatusCode && result != null && result.Success)
                {
                    // Almacenar token en el Manager
                    SessionManager.Login(result.Data.Token);
                    return (true, result.Message ?? "Bienvenido");
                }

                return (false, result?.Message ?? DiccionarioMensajes.GE.ServerError.Message);
            }
            catch
            {
                return (false, DiccionarioMensajes.GE.ServerError.Message);
            }
        }
    }
}
