using AuthComponent.Core.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace AuthComponent.Core.Services
{
    // Resultado del throttle — indica si está bloqueado y cuántos requests restan
    public record ThrottleResult(bool Bloqueado, int Restantes, string? Razon)
    {
        public static ThrottleResult Permitido(int restantes) =>
            new(false, restantes, null);
        public static ThrottleResult Excedido(string razon) =>
            new(true, 0, razon);
    }

    internal class ThrottleService(IMemoryCache _cache)
    {
        // Límites por tier — configurable
        private static readonly Dictionary<string, (int PorMinuto, int SesionesConcurrentes)> Limites = new()
        {
            { "standard", (20, 5)  },
            { "extend",  (60, 20) }
        };

        // ── Capa 1: requests por minuto por PublicId ──────────────────────────
        public ThrottleResult VerificarRateLimit(string publicId, string tier)
        {
            var limite = ObtenerLimite(tier);
            var claveContador = $"rl:{publicId}:{VentanaActual()}";

            var count = _cache.GetOrCreate(claveContador, entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(2);
                return 0;
            });

            // Incrementar de forma segura
            count++;
            _cache.Set(claveContador, count,
                new MemoryCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(2)
                });

            if (count > limite.PorMinuto)
                return ThrottleResult.Excedido(
                    $"Límite de {limite.PorMinuto} req/min superado para {publicId}");

            return ThrottleResult.Permitido(limite.PorMinuto - count);
        }

        // ── Capa 2: sesiones concurrentes activas por PublicId ────────────────
        // Esta se llama ANTES de crear la sesión nueva
        public async Task<ThrottleResult> VerificarSesionesConcurrentesAsync(
            string publicId,
            int accesoId,
            string tier,
            AppDbContext context)
        {
            var limite = ObtenerLimite(tier);

            var claveSesiones = $"sesiones:{publicId}";

            // Intentar desde caché primero
            if (!_cache.TryGetValue(claveSesiones, out int sesionesCacheadas))
            {
                // Consultar BD si no está en caché
                sesionesCacheadas = await context.Sesiones
                    .CountAsync(s => s.AccesoId == accesoId
                                  && s.Expira > DateTime.UtcNow);

                _cache.Set(claveSesiones, sesionesCacheadas,
                    new MemoryCacheEntryOptions
                    {
                        AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(30)
                    });
            }

            if (sesionesCacheadas >= limite.SesionesConcurrentes)
                return ThrottleResult.Excedido(
                    $"Límite de {limite.SesionesConcurrentes} sesiones activas superado");

            return ThrottleResult.Permitido(limite.SesionesConcurrentes - sesionesCacheadas);
        }

        // ── Capa 3: detección de spike anómalo ───────────────────────────────
        // Compara la ventana actual contra el promedio histórico de las últimas N ventanas
        public bool EsSpikeAnomalo(string publicId, int factorMultiplicador = 5)
        {
            var ventanaActual = VentanaActual();
            var claveActual = $"rl:{publicId}:{ventanaActual}";

            if (!_cache.TryGetValue(claveActual, out int countActual) || countActual == 0)
                return false;

            // Promedio de las últimas 10 ventanas
            var conteos = Enumerable.Range(1, 10)
                .Select(i => $"rl:{publicId}:{ventanaActual - i}")
                .Select(clave => _cache.TryGetValue(clave, out int c) ? c : 0)
                .ToList();

            var ventanasConDatos = conteos.Count(c => c > 0);
            if (ventanasConDatos < 3) return false; // sin historial suficiente

            var promedio = conteos.Where(c => c > 0).Average();
            return countActual > promedio * factorMultiplicador;
        }

        // ── Helpers ──────────────────────────────────────────────────────────
        private static long VentanaActual() =>
            DateTimeOffset.UtcNow.ToUnixTimeSeconds() / 60; // ventana de 1 minuto

        private static (int PorMinuto, int SesionesConcurrentes) ObtenerLimite(string tier) =>
            Limites.TryGetValue(tier, out var l) ? l : Limites["standard"];
    }
}