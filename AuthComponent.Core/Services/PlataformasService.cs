//using AuthComponent.Core.Data;
//using AuthComponent.Core.Interfaces.Services;
//using AuthComponent.Shared.Constants;
//using AuthComponent.Shared.DTOs;
//using AuthComponent.Shared.Models;
//using AuthComponent.Shared.Models.Informacion;
//using AuthComponent.Shared.Models.Relacion;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.Logging;
//using System.Net;

//namespace AuthComponent.Core.Services
//{
//    public class PlataformasService(
//        AppDbContext context,
//        ILogger<PlataformasService> logger
//    ) : IPlataformaService
//    {
//        private static readonly HttpClient _httpClient = new HttpClient(new HttpClientHandler())
//        {
//            Timeout = TimeSpan.FromSeconds(5)
//        };

//        public async Task<GeneralResponse<PagedResult<PlataformasDto>>> GetPlataformasAsync(PlataformasRequest request)
//        {
//            try
//            {
//                var query = context.Plataformas.AsQueryable();

//                // Filtro de busqueda
//                if (!string.IsNullOrEmpty(request.Search))
//                {
//                    query = query.Where(p =>
//                        p.Nombre.Contains(request.Search) ||
//                        p.Siglas.Contains(request.Search) ||
//                        p.Descripcion.Contains(request.Search));
//                }

//                // Filtro por Lenguaje
//                if (request.LenguajeId.HasValue)
//                {
//                    query = query.Where(p => p.Tecnologias.Any(l => l.Id == request.LenguajeId.Value));
//                }

//                // Filtro por Ambiente & su estatus
//                // 1. Si tenemos ambos valores
//                if (request.AmbienteId.HasValue && request.EstatusId.HasValue)
//                {
//                    query = query.Where(p => p.DetalleAmbientes
//                        .Any(a => a.AmbienteId == request.AmbienteId.Value &&
//                                  a.EstatusId == request.EstatusId.Value));
//                }
//                // 2. Si solo tenemos Ambiente
//                else if (request.AmbienteId.HasValue)
//                {
//                    query = query.Where(p => p.DetalleAmbientes
//                        .Any(a => a.AmbienteId == request.AmbienteId.Value));
//                }
//                // 3. Si solo tenemos Estatus
//                else if (request.EstatusId.HasValue)
//                {
//                    query = query.Where(p => p.DetalleAmbientes
//                        .Any(a => a.EstatusId == request.EstatusId.Value));
//                }

//                // Total de Registros
//                int totalRecords = await query.CountAsync();

//                // Seteamos la Página
//                int pageIndex = request.Page < 1 ? 1 : request.Page;

//                // Realizamos la busqueda con filtros aplicados
//                var rawData = await query
//                .Skip((request.Page < 1 ? 0 : request.Page - 1) * request.Rows)
//                .Take(request.Rows)
//                .AsSplitQuery()
//                .Select(p => new
//                {
//                    p.Id,
//                    p.Nombre,
//                    p.Siglas,
//                    p.Activa,
//                    NombresLenguajes = p.Tecnologias.Select(l => l.Tecnologia.Nombre),
//                    DetallesAmbientes = p.DetalleAmbientes
//                    .Where(a =>
//                        (!request.AmbienteId.HasValue || a.AmbienteId == request.AmbienteId.Value) &&
//                        (!request.EstatusId.HasValue || a.EstatusId == request.EstatusId.Value)
//                    )
//                    .Select(a => new
//                    {
//                        AmbienteNombre = a.Ambiente.Nombre,
//                        a.Dominio,
//                        a.IpServidor,
//                        a.TipoServidor,
//                        a.IpBaseDatos,
//                        a.TipoBaseDatos,
//                        Estatus = a.EstatusPlat.Nombre
//                    })
//                })
//                .ToListAsync();


//                // Aplicamos el formato de salida
//                var datos = rawData.Select(item => new PlataformasDto
//                {
//                    Id = item.Id,
//                    Nombre = item.Nombre,
//                    Siglas = item.Siglas,
//                    Activa = item.Activa,
//                    // Aquí hacemos el Join en memoria
//                    Lenguajes = item.NombresLenguajes.Any() ? string.Join(", ", item.NombresLenguajes) : "-",
//                    Ambientes = item.DetallesAmbientes.Select(a => new AmbienteDto
//                    {
//                        Ambiente = a.AmbienteNombre ?? "-",
//                        Dominio = a.Dominio ?? "-",
//                        IpServidor = a.IpServidor ?? "-",
//                        TipoServidor = a.TipoServidor ?? "-",
//                        IpBaseDatos = a.IpBaseDatos ?? "-",
//                        TipoBaseDatos = a.TipoBaseDatos ?? "-",
//                        Estatus =  a.Estatus
//                    }).ToList()
//                }).ToList();

//                var result = new PagedResult<PlataformasDto>
//                {
//                    Data = datos,
//                    TotalRecords = totalRecords,
//                    Page = request.Page < 1 ? 1 : request.Page,
//                    Rows = request.Rows
//                };

//                return GeneralResponse<PagedResult<PlataformasDto>>.Ok(result);
                
//            } catch (Exception ex)
//            {
//                logger.LogError(ex, "[PlataformaService:GetPlataformasAsync] Error");
//                return GeneralResponse<PagedResult<PlataformasDto>>.Failure(DiccionarioMensajes.GE.BDError);
//            }
//        }

//        public async Task<GeneralResponse<string>> NuevaPlataformaAsync(NuevaPlataformaRequest request)
//        {
//            // 1. Validamos si la Plataforma ya existe
//            bool plataformaExist = await context.Plataformas
//                .AnyAsync(p => p.Siglas == request.Siglas.Trim() || p.Nombre == request.Nombre.Trim());

//            if (plataformaExist)
//                return GeneralResponse<string>.Failure(DiccionarioMensajes.PLAT.ExistePlataforma);

//            // 2. Validaciones del ambiente
//            if (request.Ambientes != null && request.Ambientes.Any())
//            {
//                // Validamos si existen dominios repetidos en todos los ambientes
//                var dominiosEnRequest = request.Ambientes.Select(x => x.Dominio).ToList();
//                if (dominiosEnRequest.Count != dominiosEnRequest.Distinct().Count())
//                {
//                    return GeneralResponse<string>.Failure(DiccionarioMensajes.PLAT.DominiosRepetidos);
//                }

//                // Validamos si el dominio de algun ambiente ya ha sido registrado
//                bool algunDominioExisteEnBd = await context.Rel_Plataforma_Ambientes
//                    .AnyAsync(r => dominiosEnRequest.Contains(r.Dominio));

//                if (algunDominioExisteEnBd)
//                    return GeneralResponse<string>.Failure(DiccionarioMensajes.PLAT.ExisteDominio);

//                foreach (var item in request.Ambientes)
//                {
//                    // Validamos SSL
//                    (bool esValido, MensajeInfo mensaje) = await ValidarUrlSslAsync(item.Dominio);
//                    if (!esValido) return GeneralResponse<string>.Failure(mensaje);

//                    // Validamos IP's (Esto es rápido, es CPU local)
//                    if (!ValidarIp(item.IpServidor) || !ValidarIp(item.IpBaseDatos))
//                        return GeneralResponse<string>.Failure(DiccionarioMensajes.PLAT.IpInvalida);
//                }
//            }

//            try
//            {
//                // 3. Generación del AppKey
//                string appKeyGenerado = Guid.NewGuid().ToString("N");

//                // 4. Crear Objeto Plataformas
//                Plataformas plataforma = new Plataformas
//                {
//                    Nombre = request.Nombre.Trim()!,
//                    Siglas = request.Siglas.Trim()!,
//                    Responsable = request.Responsable.Trim()!,
//                    CorreoResp = request.Correo.Trim()!,
//                    Descripcion = request.Descripcion.Trim()!,
//                    AppKey = appKeyGenerado,
//                    Activa = true,
//                    DetalleAmbientes = request.Ambientes?.Select(item => new Plataforma_Ambiente
//                    {
//                        AmbienteId = item.Id,
//                        Dominio = item.Dominio.Trim(),
//                        IpServidor = item.IpServidor.Trim(),
//                        TipoServidor = item.TipoServidor.Trim(),
//                        IpBaseDatos = item.IpBaseDatos.Trim(),
//                        TipoBaseDatos = item.TipoBaseDatos.Trim(),
//                        EstatusId = item.EstatusId
//                    }).ToList() ?? new(),
//                    Tecnologias = request.Lenguajes?.Select(item => new Plataforma_Tecnologia
//                    {
//                        TecnologiaId = item
//                    }).ToList() ?? new(),

//                };

//                // Guardamos la nueva plataforma
//                context.Plataformas.Add(plataforma);
//                await context.SaveChangesAsync();

//                return GeneralResponse<string>.Ok(string.Empty);
//            } catch
//            {
//                return GeneralResponse<string>.Failure(DiccionarioMensajes.GE.BDSaveError);
//            }
//        }

//        private bool ValidarIp(string ip)
//        {
//            if (string.IsNullOrWhiteSpace(ip))
//                return false;

//            return IPAddress.TryParse(ip, out _);
//        }

//        private async Task<(bool esValida, MensajeInfo? mensaje)> ValidarUrlSslAsync(string url)
//        {
//            // 1. Validar Formato y Protocolo
//            if (!Uri.TryCreate(url, UriKind.Absolute, out Uri? uriResult) || uriResult.Scheme != Uri.UriSchemeHttps)
//            {
//                return (false, DiccionarioMensajes.PLAT.UrlInvalido);
//            }

//            // 2. Validar Existencia y SSL (Handshake)
//            try
//            {
//                using var request = new HttpRequestMessage(HttpMethod.Head, url);
//                await _httpClient.SendAsync(request);

//                return (true, null);
//            }
//            catch
//            {
//                return (false, DiccionarioMensajes.PLAT.UrlSslInvalido);
//            }
//        }
//    }
//}