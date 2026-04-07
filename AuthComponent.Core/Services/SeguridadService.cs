using AuthComponent.Core.Interfaces.Services;
using Microsoft.AspNetCore.Http;

namespace AuthComponent.Core.Services
{
    // Inyectamos IHttpContextAccessor aquí, ya que es el único que lo necesita
    public class SeguridadService(IHttpContextAccessor httpContextAccessor) : ISeguridadService
    {
        public string ObtenerIpCliente()
        {
            var context = httpContextAccessor.HttpContext;
            if (context == null) return "Unknown";

            // Prioridad a X-Forwarded-For (Proxies)
            var forwardedHeader = context.Request.Headers["X-Forwarded-For"].FirstOrDefault();
            if (!string.IsNullOrEmpty(forwardedHeader))
            {
                return forwardedHeader.Split(',')[0].Trim();
            }

            return context.Connection.RemoteIpAddress?.ToString() ?? "Unknown";
        }

        public string ObtenerCliente()
        {
            return httpContextAccessor.HttpContext?.Request.Headers["User-Agent"].ToString() ?? "Unknown";
        }

        public string ObtenerDominioOrigen()
        {
            var context = httpContextAccessor.HttpContext;
            if (context == null) return "Desconocido";

            // 1. Origin (POST/CORS)
            var origin = context.Request.Headers["Origin"].ToString();
            if (!string.IsNullOrEmpty(origin)) return origin;

            // 2. Referer (Navegación)
            var referer = context.Request.Headers["Referer"].ToString();
            if (!string.IsNullOrEmpty(referer))
            {
                try
                {
                    var uri = new Uri(referer);
                    return $"{uri.Scheme}://{uri.Host}";
                }
                catch { return referer; }
            }

            return "Desconocido (Directo/Postman)";
        }
    }
}