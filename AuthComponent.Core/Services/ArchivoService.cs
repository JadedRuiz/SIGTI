//using AuthComponent.Core.Clases.Helpers;
//using AuthComponent.Core.Interfaces.Services;
//using AuthComponent.Shared.Constants;
//using AuthComponent.Shared.DTOs;
//using AuthComponent.Shared.Models.Catalogo;
//using AuthComponent.Shared.Models.Informacion;
//using AuthComponent.Shared.Models.Relacion;
//using Microsoft.Extensions.Logging;
//using System.Security.Cryptography;
//using System.Text;
//using System.Text.Json;

//namespace AuthComponent.Core.Services
//{
//    public class ArchivoService(
//        ILogger<ArchivoService> loggger
//    ) : IArchivoService
//    {

//        public async Task<GeneralResponse<CarpetaDto>> GetRootFolderAsync(int? plataformaId, bool soloPublicas)
//        {
//            try
//            {
//                var carpeta = plataformaId == null || plataformaId == 0
//                    ? await _context.Cat_Carpetas.AsNoTracking().FirstOrDefaultAsync(x => x.Nombre == "Raiz")
//                    : await _context.Cat_Carpetas.AsNoTracking()
//                        .FirstOrDefaultAsync(x => x.PlataformaId == plataformaId && x.Activo);

//                if (carpeta == null)
//                    return GeneralResponse<CarpetaDto>.Failure(DiccionarioMensajes.FIL.FolderNotFound);

//                var data = await BuildFolderContent(carpeta, soloPublicas);

//                return GeneralResponse<CarpetaDto>.Ok(data);
//            }
//            catch (Exception ex)
//            {
//                return GeneralResponse<CarpetaDto>.Failure(DiccionarioMensajes.FIL.Mensaje(ex.Message));
//            }
//        }

//        public async Task<GeneralResponse<CarpetaDto>> GetFolderContentAsync(int carpetaId)
//        {
//            try
//            {
//                if (carpetaId == 0)
//                    return GeneralResponse<CarpetaDto>.Failure(DiccionarioMensajes.FIL.FolderNotFound);

//                var carpeta = await _context.Cat_Carpetas
//                    .AsNoTracking()
//                    .FirstOrDefaultAsync(x => x.Id == carpetaId && x.Activo);

//                if (carpeta == null)
//                    return GeneralResponse<CarpetaDto>.Failure(DiccionarioMensajes.FIL.FolderNotFound);

//                var data = await BuildFolderContent(carpeta, false);

//                return GeneralResponse<CarpetaDto>.Ok(data);
//            }
//            catch (Exception ex)
//            {
//                return GeneralResponse<CarpetaDto>.Failure(DiccionarioMensajes.FIL.Mensaje(ex.Message));
//            }
//        }

//        // Métodos para Admin. Carpetas
//        public async Task<GeneralResponse<CarpetaDto>> CreateFolderAsync(CrearCarpetaDto request)
//        {
//            string? folderPath = null;

//            await using var transaction = await _context.Database.BeginTransactionAsync();

//            try
//            {
//                if (string.IsNullOrWhiteSpace(request.Nombre))
//                    return GeneralResponse<CarpetaDto>.Failure(DiccionarioMensajes.FIL.Mensaje("El nombre de la carpeta es requerido"));

//                var folderName = string.Concat(request.Nombre.Split(Path.GetInvalidFileNameChars()));

//                var padre = await _context.Cat_Carpetas.FindAsync(request.PadreId);

//                if (padre == null)
//                    return GeneralResponse<CarpetaDto>.Failure(
//                        DiccionarioMensajes.FIL.Mensaje("No se ha encontrado la carpeta contenedora"));

//                var existe = await _context.Cat_Carpetas.AnyAsync(x =>
//                    x.PadreId == request.PadreId &&
//                    x.Nombre.ToLower() == folderName.ToLower());

//                if (existe)
//                    return GeneralResponse<CarpetaDto>.Failure(
//                        DiccionarioMensajes.FIL.FolderExist);

//                var root = await GetConfigurationDB("CARPETA_RAIZ");

//                var newRelativePath = Path.Combine(padre.RutaRelativa, folderName)
//                    .Replace("\\", "/");

//                folderPath = BuildPathHelper.BuildPath(root, newRelativePath);

//                var helper = new FileServerHelper(_context);

//                var result = await helper.ExecuteAsync(async () =>
//                {
//                    if (Directory.Exists(folderPath))
//                        return GeneralResponse<CarpetaDto>.Failure(
//                            DiccionarioMensajes.FIL.FolderServerExist);

//                    Directory.CreateDirectory(folderPath);

//                    return GeneralResponse<CarpetaDto>.Ok(new CarpetaDto());
//                });

//                if (!result.Success)
//                    return result;

//                var carpeta = new Carpetas
//                {
//                    Nombre = folderName,
//                    PadreId = request.PadreId,
//                    RutaRelativa = newRelativePath,
//                    DtCreacion = DateTime.Now,
//                    Activo = true,
//                    Publico = request.Publico
//                };

//                _context.Add(carpeta);
//                await _context.SaveChangesAsync();

//                await transaction.CommitAsync();

//                return GeneralResponse<CarpetaDto>.Ok(new CarpetaDto
//                {
//                    Id = carpeta.Id,
//                    Nombre = carpeta.Nombre,
//                    PadreId = carpeta.PadreId,
//                    DtCreacion = carpeta.DtCreacion,
//                    Publico = carpeta.Publico
//                });
//            }
//            catch (Exception ex)
//            {
//                await transaction.RollbackAsync();

//                if (!string.IsNullOrEmpty(folderPath) && Directory.Exists(folderPath))
//                {
//                    try
//                    {
//                        Directory.Delete(folderPath, true);
//                    }
//                    catch
//                    {
//                        loggger.LogError(ex, "[ArchivoService:CreateFolderAsync");
//                    }
//                }

//                return GeneralResponse<CarpetaDto>.Failure(
//                    DiccionarioMensajes.FIL.Mensaje(ex.Message));
//            }
//        }

//        public async Task<GeneralResponse<CarpetaDto>> RenameFolderAsync(UpdateCarpetaDto request)
//        {
//            await using var transaction = await _context.Database.BeginTransactionAsync();

//            try
//            {
//                var carpeta = await _context.Cat_Carpetas
//                    .FirstOrDefaultAsync(x => x.Id == request.Id);

//                if (carpeta == null)
//                    return GeneralResponse<CarpetaDto>.Failure(DiccionarioMensajes.FIL.FolderNotFound);

//                var root = await GetConfigurationDB("CARPETA_RAIZ");

//                var oldRelativePath = carpeta.RutaRelativa;

//                var parentPath = Path.GetDirectoryName(oldRelativePath)?.Replace("\\", "/") ?? "";
//                var newRelativePath = string.IsNullOrEmpty(parentPath)
//                    ? request.Nombre
//                    : $"{parentPath}/{request.Nombre}";

//                var oldFullPath = BuildPathHelper.BuildPath(root, oldRelativePath);
//                var newFullPath = BuildPathHelper.BuildPath(root, newRelativePath);

//                var helper = new FileServerHelper(_context);

//                var result = await helper.ExecuteAsync(async () =>
//                {
//                    if (!Directory.Exists(oldFullPath))
//                        return GeneralResponse<CarpetaDto>.Failure(DiccionarioMensajes.FIL.FolderServerNotFound);

//                    if (Directory.Exists(newFullPath))
//                        return GeneralResponse<CarpetaDto>.Failure(DiccionarioMensajes.FIL.FolderServerExist);

//                    Directory.Move(oldFullPath, newFullPath);

//                    return GeneralResponse<CarpetaDto>.Ok(new());
//                });

//                if (!result.Success)
//                    return result;

//                carpeta.Nombre = request.Nombre;
//                carpeta.RutaRelativa = newRelativePath;
//                carpeta.DtCreacion = DateTime.Now;

//                var subCarpetas = await _context.Cat_Carpetas
//                    .Where(x => x.RutaRelativa.StartsWith(oldRelativePath + "/"))
//                    .ToListAsync();

//                foreach (var sub in subCarpetas)
//                {
//                    sub.RutaRelativa = sub.RutaRelativa.Replace(oldRelativePath, newRelativePath);
//                }

//                var archivos = await _context.Cat_Archivos
//                    .Where(x => x.CarpetaId == carpeta.Id)
//                    .ToListAsync();

//                foreach (var archivo in archivos)
//                {
//                    archivo.RutaFisica = archivo.RutaFisica.Replace(oldRelativePath, newRelativePath);
//                }

//                await _context.SaveChangesAsync();
//                await transaction.CommitAsync();

//                return GeneralResponse<CarpetaDto>.Ok(new CarpetaDto
//                {
//                    Id = carpeta.Id,
//                    Nombre = carpeta.Nombre
//                });
//            }
//            catch (Exception ex)
//            {
//                await transaction.RollbackAsync();

//                return GeneralResponse<CarpetaDto>.Failure(
//                    DiccionarioMensajes.FIL.Mensaje(ex.Message));
//            }
//        }

//        public async Task<GeneralResponse<string>> DeleteFolderAsync(int CarpetaId)
//        {
//            await using var transaction = await _context.Database.BeginTransactionAsync();

//            try
//            {
//                var carpeta = await _context.Cat_Carpetas
//                    .FirstOrDefaultAsync(x => x.Id == CarpetaId);

//                if (carpeta == null)
//                    return GeneralResponse<string>.Failure(DiccionarioMensajes.FIL.FolderNotFound);

//                var oldPath = carpeta.RutaRelativa;

//                var subCarpetas = await _context.Cat_Carpetas
//                    .Where(x => x.RutaRelativa.StartsWith(oldPath))
//                    .ToListAsync();

//                foreach (var sub in subCarpetas)
//                {
//                    sub.Activo = false;
//                }

//                var archivos = await _context.Cat_Archivos
//                    .Where(x => x.RutaFisica.StartsWith(oldPath))
//                    .ToListAsync();

//                foreach (var archivo in archivos)
//                {
//                    archivo.Activo = false;
//                }

//                await _context.SaveChangesAsync();
//                await transaction.CommitAsync();

//                return GeneralResponse<string>.Ok("Carpeta eliminada correctamente");
//            }
//            catch (Exception ex)
//            {
//                await transaction.RollbackAsync();

//                return GeneralResponse<string>.Failure(
//                    DiccionarioMensajes.FIL.Mensaje(ex.Message));
//            }
//        }

//        // Métodos para Admin. Archivos
//        public async Task<GeneralResponse<ArchivoExplorerDto>> UploadFileAsync(SubirArchivoDto request)
//        {
//            string? fullPath = null;

//            await using var transaction = await _context.Database.BeginTransactionAsync();

//            try
//            {
//                const long maxSize = 5 * 1024 * 1024;

//                if (request.Contenido == null || request.Contenido.Length == 0)
//                    return GeneralResponse<ArchivoExplorerDto>.Failure(DiccionarioMensajes.FIL.Mensaje("Archivo vacio"));

//                if (request.Contenido.Length > maxSize)
//                    return GeneralResponse<ArchivoExplorerDto>.Failure(DiccionarioMensajes.FIL.FileMaxSize);

//                var extension = Path.GetExtension(request.Nombre)?.ToLower().Replace(".", "");

//                var extensionesPermitidas = new HashSet<string>
//                {
//                    "jpg","jpeg","png","gif","webp","pdf",
//                    "doc","docx","xls","xlsx","ppt","pptx",
//                    "txt","zip","rar"
//                };

//                var extensionesBloqueadas = new HashSet<string>
//                {
//                    "exe","bat","cmd","sh","js","php","ps1","dll","msi","vbs"
//                };

//                if (string.IsNullOrEmpty(extension))
//                    return GeneralResponse<ArchivoExplorerDto>.Failure(DiccionarioMensajes.FIL.Mensaje("Archivo sin extensión"));

//                if (extensionesBloqueadas.Contains(extension) || !extensionesPermitidas.Contains(extension))
//                    return GeneralResponse<ArchivoExplorerDto>.Failure(DiccionarioMensajes.FIL.FileFormatIncorrect);

//                var root = await GetConfigurationDB("CARPETA_RAIZ");
//                var carpeta = await _context.Cat_Carpetas.FindAsync(request.CarpetaId);

//                if (carpeta == null)
//                    return GeneralResponse<ArchivoExplorerDto>.Failure(DiccionarioMensajes.FIL.FolderNotFound);

//                var folderPath = BuildPathHelper.BuildPath(root, carpeta.RutaRelativa);

//                var fileName = Path.GetFileNameWithoutExtension(request.Nombre);
//                fileName = string.Concat(fileName.Split(Path.GetInvalidFileNameChars()));

//                var uniqueName = $"{fileName}_{Guid.NewGuid():N}.{extension}";
//                fullPath = Path.Combine(folderPath, uniqueName);

//                var helper = new FileServerHelper(_context);

//                var result = await helper.ExecuteAsync(async () =>
//                {
//                    if (!Directory.Exists(folderPath))
//                        return GeneralResponse<ArchivoExplorerDto>.Failure(DiccionarioMensajes.FIL.FolderServerNotFound);

//                    await File.WriteAllBytesAsync(fullPath, request.Contenido);

//                    return GeneralResponse<ArchivoExplorerDto>.Ok(new());
//                });

//                if (!result.Success)
//                    return result;

//                var archivo = new Archivos
//                {
//                    Nombre = fileName,
//                    CarpetaId = request.CarpetaId,
//                    Tamaño = request.Contenido.Length.ToString(),
//                    DtCreacion = DateTime.Now,
//                    TipoArchivo = extension,
//                    RutaFisica = Path.Combine(carpeta.RutaRelativa, uniqueName).Replace("\\", "/")
//                };

//                _context.Add(archivo);
//                await _context.SaveChangesAsync();
//                await transaction.CommitAsync();

//                return GeneralResponse<ArchivoExplorerDto>.Ok(new ArchivoExplorerDto
//                {
//                    Id = archivo.Id,
//                    Nombre = archivo.Nombre,
//                    Tamaño = request.Contenido.Length,
//                    TipoArchivo = archivo.TipoArchivo,
//                    CarpetaId = archivo.CarpetaId,
//                    DtCreacion = archivo.DtCreacion
//                });
//            }
//            catch (Exception ex)
//            {
//                await transaction.RollbackAsync();

//                if (!string.IsNullOrEmpty(fullPath) && File.Exists(fullPath))
//                {
//                    try
//                    {
//                        File.Delete(fullPath);
//                    } catch
//                    {
//                        loggger.LogError(ex, "[ArchivoService:UploadFile");
//                    }
//                }

//                return GeneralResponse<ArchivoExplorerDto>.Failure(DiccionarioMensajes.FIL.Mensaje(ex.Message));
//            }
//        }

//        public async Task<GeneralResponse<string>> DeleteFileAsync(int archivoId)
//        {
//            await using var transaction = await _context.Database.BeginTransactionAsync();

//            try
//            {
//                var archivo = await _context.Cat_Archivos
//                    .FirstOrDefaultAsync(x => x.Id == archivoId);

//                if (archivo == null)
//                    return GeneralResponse<string>.Failure(
//                        DiccionarioMensajes.FIL.Mensaje("El archivo a eliminar no existe"));

//                var root = await GetConfigurationDB("CARPETA_RAIZ");

//                var fullPath = BuildPathHelper.BuildPath(root, archivo.RutaFisica);

//                var helper = new FileServerHelper(_context);

//                var result = await helper.ExecuteAsync(async () =>
//                {
//                    if (!File.Exists(fullPath))
//                        return GeneralResponse<string>.Failure(
//                            DiccionarioMensajes.FIL.Mensaje("El archivo no existe en el servidor"));

//                    File.Delete(fullPath);

//                    return GeneralResponse<string>.Ok("Archivo eliminado en servidor");
//                });

//                if (!result.Success)
//                    return result;

//                archivo.Activo = false;

//                await _context.SaveChangesAsync();
//                await transaction.CommitAsync();

//                return GeneralResponse<string>.Ok("Archivo eliminado correctamente");
//            }
//            catch (Exception ex)
//            {
//                await transaction.RollbackAsync();

//                return GeneralResponse<string>.Failure(
//                    DiccionarioMensajes.FIL.Mensaje(ex.Message));
//            }
//        }

//        public async Task<GeneralResponse<object>> CreateUrlAsync(CrearUrlDto request)
//        {
//            try
//            {
//                var archivo = await _context.Cat_Archivos
//                    .Include(x => x.Carpeta)
//                    .FirstOrDefaultAsync(x => x.Id == request.ArchivoId && x.Activo);

//                if (archivo == null)
//                    return GeneralResponse<object>.Failure(
//                        DiccionarioMensajes.FIL.Mensaje("Archivo no encontrado"));

//                Plataforma_Ambiente? plataforma = null;

//                if (request.PlataformaAmbienteId != null)
//                {
//                    plataforma = await _context.Rel_Plataforma_Ambientes
//                        .Include(x => x.Plataforma)
//                        .FirstOrDefaultAsync(x => x.Id == request.PlataformaAmbienteId);
//                }

//                var token = Guid.NewGuid().ToString("N");

//                var requierePersistencia =
//                    request.Vigencia != null ||
//                    request.UnaSolaVista ||
//                    request.Tipo == 0 || // descarga
//                    !string.IsNullOrEmpty(plataforma?.Dominio);

//                if (requierePersistencia)
//                {
//                    var acceso = new ArchivoAcceso
//                    {
//                        ArchivoId = archivo.Id,
//                        Token = token,
//                        FechaExpiracion = request.Vigencia ?? DateTime.UtcNow.AddHours(1),
//                        UnaSolaVista = request.UnaSolaVista,
//                        DominioPermitido = plataforma?.Dominio,
//                        ApiKey = plataforma?.Plataforma?.AppKey,
//                        DtCreacion = DateTime.UtcNow
//                    };

//                    _context.Add(acceso);
//                    await _context.SaveChangesAsync();
//                }

//                var payload = new TokenPayload
//                {
//                    FileId = archivo.Id,
//                    Exp = request.Vigencia?.ToUniversalTime(),
//                    Type = request.Tipo, // 0=download,1=preview
//                    OneTime = request.UnaSolaVista,
//                    Domain = plataforma?.Dominio
//                };

//                var payloadJson = JsonSerializer.Serialize(payload);
//                var payloadBase64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(payloadJson));


//                var urlViewer = await GetConfigurationDB("URL_VIEWER");
//                var semilla = await GetConfigurationDB("SEMILLA_FIRMA"); 

//                var firma = GenerateHmac(payloadBase64, semilla);

//                var signedToken = $"{payloadBase64}.{firma}";

//                var method = request.Tipo == 0 ? "download" : "preview";

//                var url = $"{urlViewer}/{method}/{signedToken}";

//                return GeneralResponse<object>.Ok(new
//                {
//                    Url = url
//                });
//            }
//            catch (Exception ex)
//            {
//                return GeneralResponse<object>.Failure(
//                    DiccionarioMensajes.FIL.Mensaje(ex.Message));
//            }
//        }

//        private CarpetaDto MapCarpeta(Carpetas c) => new()
//        {
//            Id = c.Id,
//            Nombre = c.Nombre,
//            PadreId = c.PadreId,
//            DtCreacion = c.DtCreacion,
//            Publico = c.Publico
//        };

//        private ArchivoExplorerDto MapArchivo(Archivos a) => new()
//        {
//            Id = a.Id,
//            Nombre = a.Nombre,
//            Tamaño = long.Parse(a.Tamaño),
//            TipoArchivo = a.TipoArchivo,
//            Url = null,
//            DtCreacion = a.DtCreacion            
//        };

//        private string GenerateHmac(string data, string secret)
//        {
//            var key = Encoding.UTF8.GetBytes(secret);
//            using var hmac = new HMACSHA256(key);
//            var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(data));
//            return Convert.ToBase64String(hash);
//        }

//        private async Task<CarpetaDto> BuildFolderContent(Carpetas carpeta, bool soloPublicas)
//        {
//            var archivosQuery = _context.Cat_Archivos
//                .AsNoTracking()
//                .Where(x => x.CarpetaId == carpeta.Id);

//            var carpetasQuery = _context.Cat_Carpetas
//                .AsNoTracking()
//                .Where(x => x.PadreId == carpeta.Id && x.Activo);

//            if (soloPublicas)
//            {
//                carpetasQuery = carpetasQuery.Where(x => x.Publico);
//            }

//            var archivos = await archivosQuery.ToListAsync();
//            var carpetas = await carpetasQuery.ToListAsync();


//            return new CarpetaDto
//            {
//                Id  = carpeta.Id,
//                Nombre = carpeta.Nombre,
//                DtCreacion = carpeta.DtCreacion,
//                Archivos = archivos.Select(MapArchivo).ToList(),
//                SubCarpetas = carpetas.Select(MapCarpeta).ToList()
//            };
//        }

//        private async Task<string> GetConfigurationDB(string clave)
//        {
//            var config = await _context.Configuraciones
//                .Where(x => x.Clave == clave)
//                .Select(x => x.Valor)
//                .FirstOrDefaultAsync();

//            if (config == null)
//                throw new Exception("No se encontro la configuración");

//            return config;
//        }
//    }
//}
