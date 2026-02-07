using AuthComponent.Admin.Core.Interfaces;
using AuthComponent.Shared.DTOs;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace AuthComponent.Admin.Core.Services
{
    internal class UserService : IUserService
    {
        private readonly HttpClient _httpClient;

        public UserService(HttpClient httpClient)
        {
            this._httpClient = httpClient;
        }

        public async Task<UserInfoDto?> GetUserProfileAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("User/Me");

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<GeneralResponse<UserInfoDto>>();

                    if (result.Success)
                    {
                        return result?.Data;
                    }
                    return null;
                }
                return null;
            }
            catch { return null; }
        }
    }
}
