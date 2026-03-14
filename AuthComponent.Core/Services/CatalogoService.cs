using AuthComponent.Core.Data;
using AuthComponent.Core.Interfaces;
using AuthComponent.Shared.Constants;
using AuthComponent.Shared.DTOs;
using AuthComponent.Shared.Models.Catalogo;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;

namespace AuthComponent.Core.Services
{
    public class CatalogoService(
        AppDbContext _context
    ) : ICatologoService
    {
        public async Task<GeneralResponse<CatalogoResponseDto>> GetCatalogoAsync(CatalogosRequestDto requestDto)
        {
            try
            {
                List<string> columnas;
                IQueryable<CatalogosDto> query;

                switch (requestDto.Catalogo)
                {
                    case "Ambientes":

                        columnas = ["Siglas", "Nombre", "Activo", "HexColor"];

                        query = _context.Cat_Ambientes
                            .Select(x => new CatalogosDto
                            {
                                Id = x.Id,
                                Nombre = x.Nombre,
                                Siglas = x.Siglas,
                                HexColor = x.HexColor,
                                Activo = x.Activo
                            });

                        break;

                    case "Dependencias":

                        columnas = ["Siglas", "Nombre", "Activo"];

                        query = _context.Cat_Dependencias
                            .Select(x => new CatalogosDto
                            {
                                Id = x.Id,
                                Nombre = x.Nombre,
                                Siglas = x.Siglas,
                                Activo = x.Activo
                            });

                        break;

                    case "DobleFactor":

                        columnas = ["Clave", "Nombre", "Descripcion", "Activo"];

                        query = _context.Cat_DobleFactor
                            .Select(x => new CatalogosDto
                            {
                                Id = x.Id,
                                Nombre = x.Nombre,
                                Clave = x.Clave,
                                Descripcion = x.Descripcion,
                                Activo = x.Activo
                            });

                        break;

                    case "Estatus":

                        columnas = ["Tipo", "Nombre", "Activo", "HexColor"];

                        query = _context.Cat_Estatus
                            .Select(x => new CatalogosDto
                            {
                                Id = x.Id,
                                Nombre = x.Nombre,
                                Tipo = x.Tipo,
                                Activo = x.Activo,
                                HexColor = x.HexColor
                            });

                        break;

                    case "Tecnologias":

                        columnas = ["Nombre", "Version", "Tipo", "HexColor"];

                        query = _context.Cat_Tecnologias
                            .Select(x => new CatalogosDto
                            {
                                Id = x.Id,
                                Nombre = x.Nombre,
                                HexColor = x.HexColor,
                                Image = new ArchivoDto
                                {
                                    Id = 0,
                                    Nombre = "logo_tecnologia.png",
                                    Url = "https://upload.wikimedia.org/wikipedia/commons/2/27/PHP-logo.svg"
                                },
                                Tipo = x.Tipo,
                                Version = x.Version
                            });

                        break;

                    default:
                        return GeneralResponse<CatalogoResponseDto>
                            .Failure(DiccionarioMensajes.CAT.CatalogoNotFound);
                }

                if (!string.IsNullOrWhiteSpace(requestDto.Search))
                {
                    var search = requestDto.Search.ToLower();

                    query = query.Where(x =>
                        (x.Nombre != null && x.Nombre.ToLower().Contains(search)) ||
                        (x.Siglas != null && x.Siglas.ToLower().Contains(search)) ||
                        (x.Clave != null && x.Clave.ToLower().Contains(search))
                    );
                }

                var total = await query.CountAsync();

                var data = await query
                    .Skip((requestDto.Page - 1) * requestDto.Rows)
                    .Take(requestDto.Rows)
                    .ToListAsync();

                var page = requestDto.Page <= 0 ? 1 : requestDto.Page;
                var response = new CatalogoResponseDto
                {
                    Columnas = columnas,
                    Data = new ObservableCollection<CatalogosDto>(data),
                    Total = total,
                    Page = page,
                    Rows = requestDto.Rows
                };

                return GeneralResponse<CatalogoResponseDto>.Ok(response);
            }
            catch
            {
                throw;
            }
        }

        public async Task<GeneralResponse<string>> SaveCatalogoAsync(CatalogoRequestDto requestDto)
        {
            var (esValido, error) = ValidarCatalogo(requestDto);

            if (!esValido)
                return GeneralResponse<string>.Failure(DiccionarioMensajes.CAT.ValidationError(error));  // Mejor retornar que lanzar excepción

            var modelo = GetCatalogoModel(requestDto);  // Solo se llama UNA vez aquí

            if (requestDto.Data.Id != 0)
                return await UpdateCatalogo(requestDto.Catalogo, requestDto.Data.Id, modelo);
            else
                return await InsertCatalogo(requestDto.Catalogo, modelo);
        }

        public async Task<GeneralResponse<object>> GetCatalogoComboAsync(string catalogo, string? tipo = null)
        {
            try
            {

                var combo = catalogo switch
                {
                    "Ambientes" => _context.Cat_Ambientes.Where(x => x.Activo)
                                        .Select(x => new ComboBox<int> { Key = x.Siglas, Value = x.Id, HexColor = x.HexColor }),

                    "Estatus" => _context.Cat_Estatus
                                .Where(x => x.Activo && (string.IsNullOrEmpty(tipo) || x.Tipo == tipo))
                                .Select(x => new ComboBox<int> { Key = x.Nombre, Value = x.Id, HexColor = x.HexColor }),

                    "Tecnologias" => _context.Cat_Tecnologias
                                    .Where(x => x.Activo && (string.IsNullOrEmpty(tipo) || x.Tipo == tipo))
                                    .Select(x => new ComboBox<int> { Key = $"{x.Nombre} v.{x.Version}", Value = x.Id, HexColor = x.HexColor }),

                    "Dependencias" => _context.Cat_Dependencias.Where(x => x.Activo)
                                        .Select(x => new ComboBox<int> { Key = x.Siglas, Value = x.Id }),

                    "DobleFactor" => _context.Cat_DobleFactor.Where(x => x.Activo)
                                        .Select(x => new ComboBox<int> { Key = x.Nombre, Value = x.Id }),

                    _ => throw new ArgumentException($"Catálogo '{catalogo}' no reconocido")
                };

                return GeneralResponse<object>.Ok(await combo.ToListAsync());
            }
            catch (ArgumentException)
            {
                return GeneralResponse<object>.Failure(DiccionarioMensajes.CAT.CatalogoNotFound);
            }
            catch (Exception ex)
            {
                return GeneralResponse<object>.Failure(DiccionarioMensajes.GE.BDError);
            }
        }

        #region [Métodos privados]
        private object GetCatalogoModel(CatalogoRequestDto catalogo)
        {
            var data = catalogo.Data;
            return catalogo.Catalogo switch
            {
                "Ambientes" => new Ambientes { Nombre = data.Nombre, Siglas = data.Siglas, HexColor = data.HexColor, Activo = data.Activo },
                "Estatus" => new Estatus { Nombre = data.Nombre, Tipo = data.Tipo, HexColor = data.HexColor, Activo = data.Activo },
                "Dependencias" => new Dependencias { Nombre = data.Nombre, Siglas = data.Siglas, Activo = data.Activo },
                "Tecnologias" => new Tecnologias
                {
                    Nombre = data.Nombre,
                    Tipo = data.Tipo,
                    HexColor = data.HexColor,
                    ArchivoId = data.Image?.Id ?? 0,  // Null-safe
                    Version = data.Version,
                    Activo = data.Activo
                },
                "DobleFactor" => new DobleFactor { Nombre = data.Nombre, Clave = data.Clave, Descripcion = data.Descripcion, Activo = data.Activo },
                _ => throw new ArgumentException($"Catálogo '{catalogo.Catalogo}' no reconocido")
            };
        }


        private (bool, string) ValidarCatalogo(CatalogoRequestDto catalogo)
        {
            object modelo;
            try
            {
                modelo = GetCatalogoModel(catalogo);  // Captura el ArgumentException del switch
            }
            catch (ArgumentException ex)
            {
                return (false, ex.Message);
            }

            var resultados = new List<ValidationResult>();
            var contexto = new ValidationContext(modelo);
            bool esValido = Validator.TryValidateObject(modelo, contexto, resultados, validateAllProperties: true);

            return esValido
                ? (true, "")
                : (false, string.Join(", ", resultados.Select(r => r.ErrorMessage)));
        }

        private async Task<GeneralResponse<string>> InsertCatalogo(string catalogo, object modelo)
        {
            switch (catalogo)
            {
                case "Ambientes":
                    await _context.Cat_Ambientes.AddAsync(modelo as Ambientes); break;
                case "Estatus":
                    await _context.Cat_Estatus.AddAsync(modelo as Estatus); break;
                case "Dependencias":
                    await _context.Cat_Dependencias.AddAsync(modelo as Dependencias); break;
                case "Tecnologias":
                    await _context.Cat_Tecnologias.AddAsync(modelo as Tecnologias); break;
                case "DobleFactor":
                    await _context.Cat_DobleFactor.AddAsync(modelo as DobleFactor); break;
                default:
                    return GeneralResponse<string>.Failure(DiccionarioMensajes.CAT.CatalogoNotFound);
            }

            await _context.SaveChangesAsync();

            return GeneralResponse<string>.Ok("Registro guardado correctamente");
        }

        private async Task<GeneralResponse<string>> UpdateCatalogo(string catalogo, int id, object modelo)
        {
            switch (catalogo)
            {
                case "Ambientes":
                    var ambienteExistente = await _context.Cat_Ambientes.FindAsync(id);
                    if (ambienteExistente == null) return GeneralResponse<string>.Failure(DiccionarioMensajes.CAT.CatalogoNotFound);
                    var ambienteNuevo = modelo as Ambientes;
                    ambienteExistente.Nombre = ambienteNuevo.Nombre;
                    ambienteExistente.Siglas = ambienteNuevo.Siglas;
                    ambienteExistente.HexColor = ambienteNuevo.HexColor;
                    ambienteExistente.Activo = ambienteNuevo.Activo;
                    break;

                case "Estatus":
                    var estatusExistente = await _context.Cat_Estatus.FindAsync(id);
                    if (estatusExistente == null) return GeneralResponse<string>.Failure(DiccionarioMensajes.CAT.CatalogoNotFound);
                    var estatusNuevo = modelo as Estatus;
                    estatusExistente.Nombre = estatusNuevo.Nombre;
                    estatusExistente.Tipo = estatusNuevo.Tipo;
                    estatusExistente.HexColor = estatusNuevo.HexColor;
                    estatusExistente.Activo = estatusNuevo.Activo;
                    break;

                case "Dependencias":
                    var dependenciaExistente = await _context.Cat_Dependencias.FindAsync(id);
                    if (dependenciaExistente == null) return GeneralResponse<string>.Failure(DiccionarioMensajes.CAT.CatalogoNotFound);
                    var dependenciaNueva = modelo as Dependencias;
                    dependenciaExistente.Nombre = dependenciaNueva.Nombre;
                    dependenciaExistente.Siglas = dependenciaNueva.Siglas;
                    dependenciaExistente.Activo = dependenciaNueva.Activo;
                    break;

                case "Tecnologias":
                    var tecnologiaExistente = await _context.Cat_Tecnologias.FindAsync(id);
                    if (tecnologiaExistente == null) return GeneralResponse<string>.Failure(DiccionarioMensajes.CAT.CatalogoNotFound);
                    var tecnologiaNueva = modelo as Tecnologias;
                    tecnologiaExistente.Nombre = tecnologiaNueva.Nombre;
                    tecnologiaExistente.Tipo = tecnologiaNueva.Tipo;
                    tecnologiaExistente.HexColor = tecnologiaNueva.HexColor;
                    tecnologiaExistente.ArchivoId = tecnologiaNueva.ArchivoId;
                    tecnologiaExistente.Version = tecnologiaNueva.Version;
                    tecnologiaExistente.Activo = tecnologiaNueva.Activo;
                    break;

                case "DobleFactor":
                    var dobleFactorExistente = await _context.Cat_DobleFactor.FindAsync(id);
                    if (dobleFactorExistente == null) return GeneralResponse<string>.Failure(DiccionarioMensajes.CAT.CatalogoNotFound);
                    var dobleFactorNuevo = modelo as DobleFactor;
                    dobleFactorExistente.Nombre = dobleFactorNuevo.Nombre;
                    dobleFactorExistente.Clave = dobleFactorNuevo.Clave;
                    dobleFactorExistente.Descripcion = dobleFactorNuevo.Descripcion;
                    dobleFactorExistente.Activo = dobleFactorNuevo.Activo;
                    break;

                default:
                    return GeneralResponse<string>.Failure(DiccionarioMensajes.CAT.CatalogoNotFound);
            }

            await _context.SaveChangesAsync();
            return GeneralResponse<string>.Ok("Registro actualizado correctamente");
        }
        #endregion
    }
}
