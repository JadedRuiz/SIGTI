using AuthComponent.Shared.DTOs;

namespace AuthComponent.Admin.Core.Guard
{
    public static class SessionManager
    {
        public static string? Token { get; set; }
        public static UserInfoDto? CurrentUser { get; private set; }
        public static bool IsLoggedIn => !string.IsNullOrEmpty(Token);

        public static void Login(string token)
        {
            Token = token;
        }

        public static void SetUserData(UserInfoDto user) => CurrentUser = user;

        public static void Logout()
        {
            Token = null;
            CurrentUser = null;
        }
    }
}
