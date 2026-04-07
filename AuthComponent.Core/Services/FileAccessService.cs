//using AuthComponent.Core.Clases.Helpers;
//using AuthComponent.Core.Data;
//using AuthComponent.Core.Interfaces.Services;
//using AuthComponent.Shared.DTOs;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.Logging;
//using System.Security.Cryptography;
//using System.Text;
//using System.Text.Json;
//using WNet.Connection;

//namespace AuthComponent.Core.Services
//{
//    public class FileAccessService(
//        AppDbContext _context,
//        ILogger<FileAccessService> logger
//    ) : IFileAccessService
//    {
//        public async Task<IActionResult> GetFile(string token, bool preview, HttpRequest request)
//        {
//            try
//            {
//                if (string.IsNullOrEmpty(token) || !token.Contains('.'))
//                    return new UnauthorizedResult();

//                var parts = token.Split('.');
//                if (parts.Length != 2)
//                    return new UnauthorizedResult();

//                var payloadBase64 = parts[0];
//                var firma = parts[1];

//                var semilla = await GetConfigurationDB("SEMILLA_FIRMA");

//                var expected = GenerateHmac(payloadBase64, semilla);

//                if (!FixedTimeEquals(firma, expected))
//                    return new UnauthorizedResult();

//                var json = Encoding.UTF8.GetString(Base64UrlDecode(payloadBase64));
//                var data = JsonSerializer.Deserialize<TokenPayload>(json);

//                if (data == null)
//                    return new UnauthorizedResult();

//                if (data.Exp.HasValue && data.Exp < DateTime.UtcNow)
//                    return new UnauthorizedResult();

//                var acceso = await _context.ArchivoAcceso
//                    .FirstOrDefaultAsync(x => x.Token == token);

//                if (acceso != null)
//                {
//                    if (acceso.FechaExpiracion < DateTime.UtcNow)
//                        return new UnauthorizedResult();

//                    if (acceso.UnaSolaVista)
//                    {
//                        if (acceso.Usado)
//                            return new UnauthorizedResult();

//                        acceso.Usado = true;
//                        await _context.SaveChangesAsync();
//                    }

//                    if (!string.IsNullOrEmpty(acceso.DominioPermitido))
//                    {
//                        var origin = request.Headers["Origin"].ToString();

//                        if (string.IsNullOrEmpty(origin))
//                            return new UnauthorizedResult();

//                        if (!Uri.TryCreate(origin, UriKind.Absolute, out var uri))
//                            return new UnauthorizedResult();

//                        if (!uri.Host.Equals(acceso.DominioPermitido, StringComparison.OrdinalIgnoreCase))
//                            return new UnauthorizedResult();
//                    }

//                    if (!string.IsNullOrEmpty(acceso.ApiKey))
//                    {
//                        var apiKey = request.Headers["x-api-key"].ToString();

//                        if (string.IsNullOrEmpty(apiKey) || acceso.ApiKey != apiKey)
//                            return new UnauthorizedResult();
//                    }
//                }

//                var archivo = await _context.Cat_Archivos
//                    .FirstOrDefaultAsync(x => x.Id == data.FileId && x.Activo);

//                if (archivo == null)
//                    return new NotFoundObjectResult("Archivo no encontrado");

//                var root = await GetConfigurationDB("CARPETA_RAIZ");
//                var fullPath = Path.GetFullPath(BuildPathHelper.BuildPath(root, archivo.RutaFisica));

//                if (!fullPath.StartsWith(root, StringComparison.OrdinalIgnoreCase))
//                    return new UnauthorizedResult();

//                var helper = new FileServerHelper(_context);
//                var (server, credentials) = await helper.GetConfiguration();
//                NetworkConnection connection;

//                try
//                {
//                    connection = new NetworkConnection(server, credentials);
//                }
//                catch (Exception ex)
//                {
//                    logger.LogError(ex, "Error conectando al file server");
//                    return new StatusCodeResult(500);
//                }

//                if (!File.Exists(fullPath))
//                    return new NotFoundObjectResult("Archivo no encontrado");

//                var fileStream = new FileStream(
//                    fullPath,
//                    FileMode.Open,
//                    FileAccess.Read,
//                    FileShare.Read,
//                    4096,
//                    FileOptions.Asynchronous | FileOptions.SequentialScan
//                );

//                var stream = new FileStreamWithConnection(fileStream, connection);

//                var mime = MimeHelper.GetMimeType(fullPath) ?? "application/octet-stream";

//                if (acceso != null && acceso.UnaSolaVista)
//                {
//                    acceso.Usado = true;
//                    await _context.SaveChangesAsync();
//                }

//                logger.LogInformation("Archivo {FileId} accedido", data.FileId);

//                if (preview)
//                {
//                    return new FileStreamResult(stream, mime)
//                    {
//                        EnableRangeProcessing = true
//                    };
//                }

//                return new FileStreamResult(stream, mime)
//                {
//                    FileDownloadName = archivo.Nombre,
//                    EnableRangeProcessing = true
//                };
//            }
//            catch (Exception ex)
//            {
//                logger.LogError(ex, "FileAccessService:GetFile");
//                return new UnauthorizedResult();
//            }
//        }


//        private async Task<string> GetConfigurationDB(string clave)
//        {
//            var config = await _context.Configuraciones
//                .Where(x => x.Clave == clave)
//                .Select(x => x.Valor)
//                .FirstOrDefaultAsync();

//            if (config == null)
//                throw new Exception($"Configuración no encontrada: {clave}");

//            return config;
//        }

//        private string GenerateHmac(string data, string secret)
//        {
//            var key = Encoding.UTF8.GetBytes(secret);
//            using var hmac = new HMACSHA256(key);
//            var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(data));
//            return Base64UrlEncode(hash);
//        }

//        private bool FixedTimeEquals(string a, string b)
//        {
//            var bytesA = Base64UrlDecode(a);
//            var bytesB = Base64UrlDecode(b);

//            if (bytesA.Length != bytesB.Length)
//                return false;

//            return CryptographicOperations.FixedTimeEquals(bytesA, bytesB);
//        }

//        private byte[] Base64UrlDecode(string input)
//        {
//            string padded = input
//                .Replace("-", "+")
//                .Replace("_", "/");

//            switch (padded.Length % 4)
//            {
//                case 2: padded += "=="; break;
//                case 3: padded += "="; break;
//            }

//            return Convert.FromBase64String(padded);
//        }

//        private string Base64UrlEncode(byte[] input)
//        {
//            return Convert.ToBase64String(input)
//                .Replace("+", "-")
//                .Replace("/", "_")
//                .Replace("=", "");
//        }
//    }
//}