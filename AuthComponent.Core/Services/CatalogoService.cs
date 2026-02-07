using AuthComponent.Core.Data;
using AuthComponent.Core.Interfaces;
using AuthComponent.Shared.Constants;
using AuthComponent.Shared.DTOs;
using AuthComponent.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace AuthComponent.Core.Services
{
    public class CatalogoService(
        AppDbContext _context
    ) : ICatologoService
    {
        public async Task<GeneralResponse<CatResult>> GetAmbientesAsync()
        {
            try
            {
                List<ComboBox> catalogo = await _context.Cat_Ambientes.
                    Select(c => new ComboBox
                    {
                        Key = c.Nombre,
                        Value = c.Id
                    }).ToListAsync();

                if (catalogo != null)
                {
                    return GeneralResponse<CatResult>.Ok(new CatResult
                    {
                        Catalogo = "Catálogo Ambientes",
                        Data = catalogo
                    });
                }

                return GeneralResponse<CatResult>.Ok(new CatResult());                
            } catch {
                throw;
            }
        }

        public async Task<GeneralResponse<CatResult>> GetEstatusPlatAsync()
        {
            try
            {
                List<ComboBox> catalogo = await _context.Cat_EstatusPlataformas.
                    Select(c => new ComboBox
                    {
                        Key = c.Nombre,
                        Value = c.Id
                    }).ToListAsync();

                if (catalogo != null)
                {
                    return GeneralResponse<CatResult>.Ok(new CatResult
                    {
                        Catalogo = "Catálogo Lenguajes",
                        Data = catalogo
                    });
                }

                return GeneralResponse<CatResult>.Ok(new CatResult());
            }
            catch
            {
                throw;
            }
        }

        public async Task<GeneralResponse<CatResult>> GetComboLenguajesAsync()
        {
            try
            {
                List<ComboBox> catalogo = await _context.Cat_Lenguajes.
                    Select(c => new ComboBox
                    {
                        Key = c.Nombre + $" ({c.Version})",
                        Value = c.Id
                    }).ToListAsync();

                if (catalogo != null)
                {
                    return GeneralResponse<CatResult>.Ok(new CatResult
                    {
                        Catalogo = "Catálogo Lenguajes",
                        Data = catalogo
                    });
                }

                return GeneralResponse<CatResult>.Ok(new CatResult());
            }
            catch
            {
                throw;
            }
        }

        public async Task<GeneralResponse<CatResult<LenguajeDto>>> GetCatLenguajesAsync()
        {
            try
            {
                List<LenguajeDto> catalogo = await _context.Cat_Lenguajes.
                    Select(c => new LenguajeDto
                    {
                        Id = c.Id,
                        Nombre = c.Nombre,
                        Version = c.Version,
                        HexColor = c.HexColor,
                        Tipo = c.Descripcion
                    }).ToListAsync();

                if (catalogo != null)
                {
                    return GeneralResponse<CatResult<LenguajeDto>>.Ok(new CatResult<LenguajeDto>
                    {
                        Catalogo = "Catálogo Lenguajes",
                        Data = catalogo
                    });
                }

                return GeneralResponse<CatResult<LenguajeDto>>.Ok(new());
            }
            catch
            {
                throw;
            }
        }

        public async Task<GeneralResponse<LenguajeDto>> NuevoLenguaje(NuevoLenguajeRequest request)
        {
            try
            {
                // 1. Validaciones
                bool lenguajeExist = await _context.Cat_Lenguajes.AnyAsync(l => (l.Nombre == request.Nombre && l.Version == request.Version));
                if (lenguajeExist) return GeneralResponse<LenguajeDto>.Failure(DiccionarioMensajes.CAT.ExisteLenguaje);

                Cat_Lenguaje lenguaje = new Cat_Lenguaje
                {
                    Nombre = request.Nombre,
                    Descripcion = request.Descripcion,
                    HexColor = request.HexColor,
                    Version = request.Version
                };
                
                _context.Cat_Lenguajes.Add(lenguaje);
                await _context.SaveChangesAsync();

                return GeneralResponse<LenguajeDto>.Ok(new LenguajeDto
                {
                    Nombre = lenguaje.Nombre,
                    Version = lenguaje.Version,
                    HexColor = lenguaje.HexColor,
                    Tipo = lenguaje.Descripcion
                });
            } catch
            {
                return GeneralResponse<LenguajeDto>.Failure(DiccionarioMensajes.GE.BDSaveError);
            }
        }
    }
}
