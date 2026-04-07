using AuthComponent.Core.Interfaces.Repositories;
using AuthComponent.Core.Interfaces.Services;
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

    internal class ThrottleService : IThrottleService
    {
        private readonly IMemoryCache _cache;
        private readonly IAccesoRepository _accesoRepository;

        // Lock por clave para evitar race conditions
        private static readonly Dictionary<string, object> _locks = new();

        // Límites por tier — configurable
        private static readonly Dictionary<string, (int PorMinuto, int SesionesConcurrentes)> Limites = new()
        {
            { "standard", (20, 5)  },
            { "extend",  (60, 20) }
        };

        public ThrottleService(
            IMemoryCache cache,
            IAccesoRepository accesoRepository)
        {
            _cache = cache;
            _accesoRepository = accesoRepository;
        }

        // ── Capa 1: requests por minuto por PublicId ──────────────────────────
        public ThrottleResult VerificarRateLimit(string publicId, string tier)
        {
            var limite = ObtenerLimite(tier);
            var claveContador = $"rl:{publicId}:{VentanaActual()}";

            var lockObj = ObtenerLock(claveContador);

            int count;

            lock (lockObj)
            {
                count = _cache.GetOrCreate(claveContador, entry =>
                {
                    entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(2);
                    return 0;
                });

                count++;

                _cache.Set(claveContador, count,
                    new MemoryCacheEntryOptions
                    {
                        AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(2)
                    });
            }

            if (count > limite.PorMinuto)
                return ThrottleResult.Excedido(
                    $"Límite de {limite.PorMinuto} req/min superado para {publicId}");

            return ThrottleResult.Permitido(limite.PorMinuto - count);
        }

        // ── Capa 2: sesiones concurrentes activas por PublicId ────────────────
        public async Task<ThrottleResult> VerificarSesionesConcurrentesAsync(
            string publicId,
            int accesoId,
            string tier)
        {
            var limite = ObtenerLimite(tier);
            var claveSesiones = $"sesiones:{publicId}";

            if (!_cache.TryGetValue(claveSesiones, out int sesionesCacheadas))
            {
                sesionesCacheadas = await _accesoRepository
                    .GetCachedAccessSessionsAsync(accesoId);

                _cache.Set(claveSesiones, sesionesCacheadas,
                    new MemoryCacheEntryOptions
                    {
                        AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(30)
                    });
            }

            if (sesionesCacheadas >= limite.SesionesConcurrentes)
                return ThrottleResult.Excedido(
                    $"Límite de {limite.SesionesConcurrentes} sesiones activas superado");

            return ThrottleResult.Permitido(
                limite.SesionesConcurrentes - sesionesCacheadas);
        }

        // ── Capa 3: detección de spike anómalo ───────────────────────────────
        public bool EsSpikeAnomalo(string publicId, int factorMultiplicador = 5)
        {
            var ventanaActual = VentanaActual();
            var claveActual = $"rl:{publicId}:{ventanaActual}";

            if (!_cache.TryGetValue(claveActual, out int countActual) || countActual == 0)
                return false;

            var conteos = Enumerable.Range(1, 10)
                .Select(i => $"rl:{publicId}:{ventanaActual - i}")
                .Select(clave => _cache.TryGetValue(clave, out int c) ? c : 0)
                .ToList();

            var ventanasConDatos = conteos.Count(c => c > 0);
            if (ventanasConDatos < 3) return false;

            var promedio = conteos.Where(c => c > 0).Average();
            return countActual > promedio * factorMultiplicador;
        }

        // ── Helpers ──────────────────────────────────────────────────────────
        private static long VentanaActual() =>
            DateTimeOffset.UtcNow.ToUnixTimeSeconds() / 60;

        private static (int PorMinuto, int SesionesConcurrentes) ObtenerLimite(string tier) =>
            Limites.TryGetValue(tier, out var l) ? l : Limites["standard"];

        private static object ObtenerLock(string key)
        {
            lock (_locks)
            {
                if (!_locks.ContainsKey(key))
                    _locks[key] = new object();

                return _locks[key];
            }
        }
    }
}