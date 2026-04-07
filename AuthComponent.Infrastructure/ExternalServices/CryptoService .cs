using AuthComponent.Core.Interfaces.Services;
using System.Security.Cryptography;
using System.Text;

namespace AuthComponent.Infrastructure.ExternalServices
{
    internal class CryptoService : ICryptoService
    {
        public string GenerateHmac(string data, string secret)
        {
            var key = Encoding.UTF8.GetBytes(secret);

            using var hmac = new HMACSHA256(key);
            var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(data));

            return Base64UrlEncode(hash);
        }

        private static string Base64UrlEncode(byte[] input)
        {
            return Convert.ToBase64String(input)
                .Replace("+", "-")
                .Replace("/", "_")
                .Replace("=", "");
        }
    }
}