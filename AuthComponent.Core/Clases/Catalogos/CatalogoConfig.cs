//using AuthComponent.Core.Data;
//using AuthComponent.Shared.DTOs;

//namespace AuthComponent.Core.Clases.Catalogos
//{
//    public class CatalogoConfig
//    {
//        public List<string> Columnas { get; set; } = []; 
//        public List<string> CamposBusqueda { get; set; } = ["Nombre"];
//        public Dictionary<string, string>? DiccionarioTipos { get; set; }
//        public Func<CatalogosDto, object> CreateModel { get; set; } = default!;
//        public Func<AppDbContext, IQueryable<CatalogosDto>> Query { get; set; } = default!;
//        public Func<AppDbContext, IQueryable<ComboBox<int>>> ComboQuery { get; set; } = default!;
//        public Func<AppDbContext, object, Task> InsertModel { get; set; } = default!;
//        public Func<AppDbContext, int, object, Task<bool>> UpdateModel { get; set; } = default!;
//    }
//}
