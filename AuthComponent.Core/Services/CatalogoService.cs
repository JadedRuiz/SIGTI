//using AuthComponent.Core.Clases.Catalogos;
//using AuthComponent.Core.Data;
//using AuthComponent.Core.Interfaces.Services;
//using AuthComponent.Shared.Constants;
//using AuthComponent.Shared.DTOs;
//using AuthComponent.Shared.Models.Catalogo;
//using Microsoft.EntityFrameworkCore;
//using System.Collections.ObjectModel;
//using System.ComponentModel.DataAnnotations;

//namespace AuthComponent.Core.Services
//{
//    public class CatalogoService(
//        AppDbContext _context
//    ) : ICatologoService
//    {
//        private readonly Dictionary<string, CatalogoConfig> _catalogos = CatalogoRegistry.Map;

//        /*
//         * Método Génerico para recuperar un Catalogo
//         */
//        public async Task<GeneralResponse<CatalogoResponseDto>> GetCatalogoAsync(CatalogosRequestDto requestDto)
//        {
//            try
//            {
//                if (!_catalogos.TryGetValue(requestDto.Catalogo, out var config))
//                    return GeneralResponse<CatalogoResponseDto>
//                        .Failure(DiccionarioMensajes.CAT.CatalogoNotFound);

//                var query = config.Query(_context);

//                if (!string.IsNullOrWhiteSpace(requestDto.Search))
//                {
//                    var search = requestDto.Search.ToLower();
//                    var campos = config.CamposBusqueda;

//                    query = query.Where(x =>
//                       (campos.Contains("Nombre") && x.Nombre != null && x.Nombre.ToLower().Contains(search)) ||
//                       (campos.Contains("Siglas") && x.Siglas != null && x.Siglas.ToLower().Contains(search)) ||
//                       (campos.Contains("Clave") && x.Clave != null && x.Clave.ToLower().Contains(search))
//                   );
//                }

//                if (requestDto.Filtros != null)
//                {
//                    if (!string.IsNullOrEmpty(requestDto.Filtros.Tipo))
//                    {
//                        query = query.Where(x => x.Tipo ==  requestDto.Filtros.Tipo);
//                    }
//                }

//                var total = await query.CountAsync();

//                var page = requestDto.Page <= 0 ? 1 : requestDto.Page;

//                var data = await query
//                    .Skip((requestDto.Page - 1) * requestDto.Rows)
//                    .Take(requestDto.Rows)
//                    .ToListAsync();

//                if (config.DiccionarioTipos != null)
//                {
//                    foreach (var item in data)
//                        item.sTipo = config.DiccionarioTipos.GetValueOrDefault(item.Tipo);
//                }

//                var response = new CatalogoResponseDto
//                {
//                    Columnas = config.Columnas,
//                    Data = new ObservableCollection<CatalogosDto>(data),
//                    Total = total,
//                    Page = page,
//                    Rows = requestDto.Rows
//                };

//                return GeneralResponse<CatalogoResponseDto>.Ok(response);
//            }
//            catch
//            {
//                throw;
//            }
//        }

//        /*
//         * Método para Obtener un Catalogo en Tipo ComboBox
//         */
//        public async Task<GeneralResponse<object>> GetCatalogoComboAsync(string catalogo, string? tipo = null)
//        {
//            try
//            {
//                if (!_catalogos.TryGetValue(catalogo, out var config))
//                    return GeneralResponse<object>
//                        .Failure(DiccionarioMensajes.CAT.CatalogoNotFound);

//                var combo = config.ComboQuery(_context);

//                return GeneralResponse<object>.Ok(await combo.ToListAsync());
//            }
//            catch (ArgumentException)
//            {
//                return GeneralResponse<object>.Failure(DiccionarioMensajes.CAT.CatalogoNotFound);
//            }
//            catch (Exception ex)
//            {
//                return GeneralResponse<object>.Failure(DiccionarioMensajes.GE.BDError);
//            }
//        }

//        /*
//         * Método Génerico para Guardar cualquier tipo de Catálogo
//         */

//        public async Task<GeneralResponse<string>> SaveCatalogoAsync(CatalogoRequestDto requestDto)
//        {
//            if (!_catalogos.TryGetValue(requestDto.Catalogo, out var config))
//                return GeneralResponse<string>.Failure(DiccionarioMensajes.CAT.CatalogoNotFound);

//            var modelo = config.CreateModel(requestDto.Data);

//            var resultados = new List<ValidationResult>();
//            var contexto = new ValidationContext(modelo);

//            if (!Validator.TryValidateObject(modelo, contexto, resultados, true))
//                return GeneralResponse<string>.Failure(
//                    DiccionarioMensajes.CAT.ValidationError(
//                        string.Join(", ", resultados.Select(x => x.ErrorMessage))
//                    ));

//            if (requestDto.Data.Id != 0)
//            {
//                var ok = await config.UpdateModel(_context, requestDto.Data.Id, modelo);

//                if (!ok)
//                    return GeneralResponse<string>.Failure(DiccionarioMensajes.GE.BDSaveError);
//            }
//            else
//            {
//                await config.InsertModel(_context, modelo);
//            }

//            await _context.SaveChangesAsync();

//            return GeneralResponse<string>.Ok("Registro guardado correctamente");
//        }
//    }
//}
