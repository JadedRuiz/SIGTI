//using AuthComponent.Shared.Constants;
//using AuthComponent.Shared.DTOs;
//using AuthComponent.Shared.Models.Catalogo;

//namespace AuthComponent.Core.Clases.Catalogos
//{
//    public static class CatalogoRegistry
//    {
//        public static Dictionary<string, CatalogoConfig> Map = new()
//        {
//            ["Ambientes"] = new CatalogoConfig
//            {
//                Columnas = ["Siglas", "Nombre", "Activo", "HexColor"],
//                CamposBusqueda = ["Nombre", "Sigla"],
//                CreateModel = dto => new Ambientes
//                {
//                    Nombre = dto.Nombre,
//                    Siglas = dto.Siglas,
//                    HexColor = dto.HexColor,
//                    Activo = dto.Activo
//                },
//                Query = ctx => ctx.Cat_Ambientes.Select(x => new CatalogosDto
//                {
//                    Id = x.Id,
//                    Nombre = x.Nombre,
//                    Siglas = x.Siglas,
//                    HexColor = x.HexColor,
//                    Activo = x.Activo
//                }),
//                ComboQuery = ctx => ctx.Cat_Ambientes
//                    .Where(x => x.Activo)
//                    .Select(x => new ComboBox<int>
//                    {
//                        Key = x.Nombre,
//                        Value = x.Id,
//                        HexColor = x.HexColor,
//                    }),
//                InsertModel = async (ctx, model) =>
//                {
//                    await ctx.Cat_Ambientes.AddAsync((Ambientes)model);
//                },
//                UpdateModel = async (ctx, id, model) =>
//                {
//                    var entity = await ctx.Cat_Ambientes.FindAsync(id);
//                    if (entity == null) return false;

//                    var m = (Ambientes)model;

//                    entity.Nombre = m.Nombre;
//                    entity.Siglas = m.Siglas;
//                    entity.HexColor = m.HexColor;
//                    entity.Activo = m.Activo;

//                    return true;
//                }
//            },

//            ["Dependencias"] = new CatalogoConfig
//            {
//                Columnas = ["Siglas", "Nombre", "Activo"],
//                CamposBusqueda = ["Nombre", "Sigla"],
//                CreateModel = dto => new Dependencias { Nombre = dto.Nombre, Siglas = dto.Siglas, Activo = dto.Activo },
//                Query = ctx => ctx.Cat_Dependencias.Select(x => new CatalogosDto
//                {
//                    Id = x.Id,
//                    Nombre = x.Nombre,
//                    Siglas = x.Siglas,
//                    Activo = x.Activo
//                }),
//                ComboQuery = ctx => ctx.Cat_Dependencias
//                    .Where(x => x.Activo)
//                    .Select(x => new ComboBox<int>
//                    {
//                        Key = x.Nombre,
//                        Value = x.Id
//                    }),
//                InsertModel = async (ctx, model) =>
//                {
//                    await ctx.Cat_Dependencias.AddAsync((Dependencias)model);
//                },
//                UpdateModel = async (ctx, id, model) =>
//                {
//                    var entity = await ctx.Cat_Dependencias.FindAsync(id);
//                    if (entity == null) return false;

//                    var m = (Dependencias)model;

//                    entity.Nombre = m.Nombre;
//                    entity.Siglas = m.Siglas;
//                    entity.Activo = m.Activo;

//                    return true;
//                }
//            },

//            ["DobleFactor"] = new CatalogoConfig
//            {
//                Columnas = ["Clave", "Nombre", "Descripcion", "Activo"],
//                CamposBusqueda = ["Nombre", "Clave"],
//                CreateModel = dto => new DobleFactor
//                {
//                    Nombre = dto.Nombre,
//                    Clave = dto.Clave,
//                    Descripcion = dto.Descripcion,
//                    Activo = dto.Activo,
//                },
//                Query = ctx => ctx.Cat_DobleFactor.Select(x => new CatalogosDto
//                {
//                    Id = x.Id,
//                    Nombre = x.Nombre,
//                    Clave = x.Clave,
//                    Descripcion = x.Descripcion,
//                    Activo = x.Activo
//                }),
//                ComboQuery = ctx => ctx.Cat_DobleFactor
//                    .Where(x => x.Activo)
//                    .Select(x => new ComboBox<int>
//                    {
//                        Key = x.Nombre,
//                        Value = x.Id
//                    }),
//                InsertModel = async (ctx, model) =>
//                {
//                    await ctx.Cat_DobleFactor.AddAsync((DobleFactor)model);
//                },
//                UpdateModel = async (ctx, id, model) =>
//                {
//                    var entity = await ctx.Cat_DobleFactor.FindAsync(id);
//                    if (entity == null) return false;

//                    var m = (DobleFactor)model;

//                    entity.Nombre = m.Nombre;
//                    entity.Clave = m.Clave;
//                    entity.Descripcion = m.Descripcion;
//                    entity.Activo = m.Activo;

//                    return true;
//                }
//            },

//            ["Estatus"] = new CatalogoConfig
//            {
//                Columnas = ["Tipo", "Nombre", "Activo", "HexColor"],
//                CamposBusqueda = ["Nombre"],
//                DiccionarioTipos = DiccionarioTipos.TipoEstatus.Map,
//                CreateModel = dto => new Estatus
//                {
//                    Tipo = dto.Tipo,
//                    Nombre = dto.Nombre,
//                    HexColor = dto.HexColor,
//                    Activo = dto.Activo
//                },
//                Query = ctx => ctx.Cat_Estatus.Select(x => new CatalogosDto
//                {
//                    Id = x.Id,
//                    Nombre = x.Nombre,
//                    Tipo = x.Tipo,
//                    HexColor = x.HexColor,
//                    Activo = x.Activo
//                }),
//                ComboQuery = ctx => ctx.Cat_Estatus
//                    .Where(x => x.Activo)
//                    .Select(x => new ComboBox<int>
//                    {
//                        Key = x.Nombre,
//                        Value = x.Id,
//                        HexColor= x.HexColor,
//                    }),
//                InsertModel = async (ctx, model) =>
//                {
//                    await ctx.Cat_Estatus.AddAsync((Estatus)model);
//                },
//                UpdateModel = async (ctx, id, model) =>
//                {
//                    var entity = await ctx.Cat_Estatus.FindAsync(id);
//                    if (entity == null) return false;

//                    var m = (Estatus)model;

//                    entity.Nombre = m.Nombre;
//                    entity.Tipo = m.Tipo;
//                    entity.HexColor = m.HexColor;
//                    entity.Activo = m.Activo;

//                    return true;
//                }                
//            },

//            ["Tecnologias"] = new CatalogoConfig
//            {
//                Columnas = ["Nombre", "Version", "Tipo", "HexColor", "Activo"],
//                CamposBusqueda = ["Nombre", "Version"],
//                DiccionarioTipos = DiccionarioTipos.TipoTecnologias.Map,
//                CreateModel = dto => new Tecnologias
//                {
//                    Nombre = dto.Nombre,
//                    Tipo = dto.Tipo,
//                    Version = dto.Version,
//                    HexColor = dto.HexColor,
//                    Activo = dto.Activo,
//                },
//                Query = ctx => ctx.Cat_Tecnologias.Select(x => new CatalogosDto
//                {
//                    Id = x.Id,
//                    Nombre = x.Nombre,
//                    HexColor = x.HexColor,
//                    Version = x.Version,
//                    Tipo = x.Tipo,
//                    Image = new ArchivoDto
//                    {
//                        Id = 0,
//                        Nombre = "logo_tecnologia.png",
//                        Url = "https://upload.wikimedia.org/wikipedia/commons/2/27/PHP-logo.svg"
//                    },
//                    Activo = x.Activo
//                }),
//                ComboQuery = ctx => ctx.Cat_Tecnologias
//                    .Where(x => x.Activo)
//                    .Select(x => new ComboBox<int>
//                    {
//                        Key = $"{x.Nombre} v.{x.Version}",
//                        Value = x.Id,
//                        HexColor = x.HexColor
//                    }),
//                InsertModel = async (ctx, model) =>
//                {
//                    await ctx.Cat_Tecnologias.AddAsync((Tecnologias)model);
//                },
//                UpdateModel = async (ctx, id, model) =>
//                {
//                    var entity = await ctx.Cat_Tecnologias.FindAsync(id);
//                    if (entity == null) return false;

//                    var m = (Tecnologias)model;

//                    entity.Nombre = m.Nombre;
//                    entity.Tipo = m.Tipo;
//                    entity.Version = m.Version;
//                    entity.HexColor = m.HexColor;
//                    entity.Activo = m.Activo;

//                    return true;
//                }
//            }
//        };
//    }
//}