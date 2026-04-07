//using AuthComponent.Core.Data;
//using Microsoft.EntityFrameworkCore;
//using System.Diagnostics;
//using System.Net;
//using WNet.Connection;

//namespace AuthComponent.Core.Clases.Helpers
//{
//    public class FileServerHelper
//    {
//        private readonly AppDbContext _context;

//        private (string server, NetworkCredential credentials)? _cache;
//        private DateTime _lastLoad = DateTime.MinValue;
//        private readonly TimeSpan _cacheDuration = TimeSpan.FromMinutes(10);

//        public FileServerHelper(AppDbContext context)
//        {
//            _context = context;
//        }

//        public async Task<T> ExecuteAsync<T>(Func<Task<T>> action)
//        {
//            var (server, credentials) = await GetConfiguration();

//            using (new NetworkConnection(server, credentials))
//            {
//                return await action();
//            }
//        }

//        public async Task ExecuteAsync(Func<Task> action)
//        {
//            var (server, credentials) = await GetConfiguration();

//            using (new NetworkConnection(server, credentials))
//            {
//                await action();
//            }
//        }

//        public async Task<(string server, NetworkCredential credentials)> GetConfiguration()
//        {
//            if (_cache.HasValue && DateTime.Now - _lastLoad < _cacheDuration)
//                return _cache.Value;

//            var config = await _context.Configuraciones
//                .Where(x =>
//                    x.Clave == "CARPETA_RAIZ" ||
//                    x.Clave == "USUARIO_RED" ||
//                    x.Clave == "PASSWORD_RED")
//                .ToListAsync();

//            var dict = config.ToDictionary(x => x.Clave, x => x.Valor);

//            if (!dict.TryGetValue("CARPETA_RAIZ", out var server) ||
//                !dict.TryGetValue("USUARIO_RED", out var user) ||
//                !dict.TryGetValue("PASSWORD_RED", out var password))
//            {
//                throw new Exception("Configuración de servidor de archivos incompleta");
//            }

//            var credentials = new NetworkCredential(user, password);

//            _cache = (server, credentials);
//            _lastLoad = DateTime.Now;

//            return _cache.Value;
//        }
//    }
//}