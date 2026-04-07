//using AuthComponent.Core.Data;
//using AuthComponent.Shared.DTOs;
//using Microsoft.EntityFrameworkCore;
//using System.Net;
//using System.Net.Http.Json;
//using System.Text.Json.Nodes;
//using AuthComponent.Shared.Models.Informacion;

//namespace AuthComponent.Core.Services
//{
//    public class WSSeguridadService
//    {
//        private readonly HttpClient _httpClient;
//        private readonly AppDbContext _context;

//        public WSSeguridadService(HttpClient httpClient, AppDbContext context)
//        {
//            _httpClient = httpClient;
//            _context = context;
//        }

//        public async Task<SeguridadResponseDto> EjecutaWS(string webservice, string method, string parameters)
//        {
//            try
//            {
//                // 1. Recuperamos la configuración
//                var claves = new[] { "URL_SEGURIDAD", "USR_SEGURIDAD", "PWD_SEGURIDAD", "KEY_SEGURIDAD", "TOKEN_SEGURIDAD" };

//                var configEntities = await _context.Configuraciones
//                    .Where(c => claves.Contains(c.Clave))
//                    .ToListAsync();

//                var configs = configEntities.ToDictionary(c => c.Clave, c => c.Valor);

//                // 2. Recuperamos el token
//                var getTokenResponse = await GetToken(configs, configEntities);

//                // 3. Validamos que el token haya regresado éxitosamente
//                if (getTokenResponse.lError)
//                {
//                    return getTokenResponse;
//                }

//                // 4. Preparamos los datos de envio
//                var url = $"{configs["URL_SEGURIDAD"]}/WSService.asmx/EjecutaWS";
//                var token = getTokenResponse.Respuesta?.ToString() ?? "";
//                var payload = new
//                {
//                    webService = webservice,
//                    metodo = method,
//                    parametros = parameters
//                };

//                // 5. Realizamos el envio de la peticion Ejecuta WS
//                using var requestClient = new HttpRequestMessage(HttpMethod.Post, url);

//                requestClient.Headers.Add("token", token);
//                requestClient.Content = JsonContent.Create(payload);

//                var response = await _httpClient.SendAsync(requestClient);

//                // 6. Leemos la respuesta y la devolvemos
//                if(response.IsSuccessStatusCode)
//                {
//                    var contenidoJson = await response.Content.ReadFromJsonAsync<SeguridadResponseDto>();
//                    return contenidoJson ?? new SeguridadResponseDto { lError = true, cError = "Respuesta vacía" };
//                }

//                return new SeguridadResponseDto
//                {
//                    lError = true,
//                    cError = $"Error en capa de seguridad. Estatus: {response.StatusCode}",
//                    Respuesta = null
//                };
//            } catch (Exception ex)
//            {
//                return new SeguridadResponseDto
//                {
//                    cError = ex.Message,
//                    lError = true
//                };
//            }
//        }

//        private async Task<SeguridadResponseDto> GetToken(Dictionary<string, string> configs, List<Configuracion> configEntities)
//        {
//            try
//            {
//                // 1. Validamos que la configuracion ha sido recibida
//                if (!configs.ContainsKey("URL_SEGURIDAD") || !configs.ContainsKey("USR_SEGURIDAD"))
//                {
//                    throw new Exception("Faltan configuraciones críticas (URL o Usuario) en la base de datos.");
//                }

//                if (await ValidateToken(configs))
//                {
//                    return new SeguridadResponseDto { lError = false, Respuesta = JsonValue.Create(configs["TOKEN_SEGURIDAD"]) };
//                }

//                // 3. Petición POST para generar un nuevo token
//                var url = $"{configs["URL_SEGURIDAD"]}/WSSession.asmx/IniciaSesion";
//                var payload = new
//                {
//                    usuario = configs["USR_SEGURIDAD"],
//                    pwd = configs["PWD_SEGURIDAD"],
//                    key = configs.GetValueOrDefault("KEY_SEGURIDAD")
//                };

//                var response = await _httpClient.PostAsJsonAsync(url, payload);

//                // 4. Lógica de Respuesta basada en Headers y Status Code
//                if (response.StatusCode == HttpStatusCode.Created)
//                {
//                    // Buscamos el token en los HEADERS
//                    if (response.Headers.TryGetValues("token", out var headerValues))
//                    {
//                        string nuevoToken = headerValues.FirstOrDefault() ?? "";

//                        // 5. Respondemos y Almacenamos el nuevo token
//                        var entidadToken = configEntities.FirstOrDefault(c => c.Clave == "TOKEN_SEGURIDAD");

//                        if (entidadToken != null)
//                        {
//                            entidadToken.Valor = nuevoToken;
//                            _context.Configuraciones.Update(entidadToken);
//                            await _context.SaveChangesAsync();
//                        }

//                        return new SeguridadResponseDto { lError = false, Respuesta = JsonValue.Create(nuevoToken) };
//                    }
//                    else
//                    {
//                        // Respondió 200 pero no mandó el header esperado
//                        throw new Exception("El servicio externo respondió OK, pero no se encontró el header 'token'.");
//                    }
//                }
//                else if (response.StatusCode == HttpStatusCode.Unauthorized)
//                {
//                    return new SeguridadResponseDto
//                    {
//                        lError = true,
//                        cError = "No Autorizado: Credenciales de seguridad inválidas (401).",
//                        Respuesta = null
//                    };
//                }
//                else
//                {
//                    // Cualquier otro error (500, 404, etc.)
//                    return new SeguridadResponseDto
//                    {
//                        lError = true,
//                        cError = $"Error en capa de seguridad. Estatus: {response.StatusCode}",
//                        Respuesta = null
//                    };
//                }
//            }
//            catch (Exception ex)
//            {
//                return new SeguridadResponseDto
//                {
//                    cError = ex.Message,
//                    lError = true,
//                    Respuesta = null
//                };
//            }
//        }

//        private async Task<Boolean> ValidateToken(Dictionary<string, string> config)
//        {
//            try
//            {
//                // 1. Validamos que el TOKEN almacenado no se encuentre vacio
//                if (string.IsNullOrEmpty(config.GetValueOrDefault("TOKEN_SEGURIDAD"))) return false;

//                // 1. Armamos los datos a enviar
//                var url = $"{config["URL_SEGURIDAD"]}/WSService.asmx/validador";
//                var payload = new { token = config["TOKEN_SEGURIDAD"] };

//                // 3. Enviamos la peticion POST para validar 
//                var response = await _httpClient.PostAsJsonAsync(url, payload);

//                if (!response.IsSuccessStatusCode) return false;

//                // 4. Leemos la respuesta
//                var contenidoJson = await response.Content.ReadFromJsonAsync<SeguridadValidadorResponseDto>();

//                return contenidoJson?.iError == 0;
//            }
//            catch
//            {
//                return false;
//            }
//        }
//    }
//}