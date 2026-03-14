using AuthComponent.Shared.Models.Informacion;
using System.ComponentModel.DataAnnotations;

namespace AuthComponent.Shared.Models.Catalogo
{
    public class Permisos
    {
        [Key] public int Id { get; set; }
        public int IdPlataforma { get; set; }
        public Plataformas Plataforma { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public bool Activo { get; set; }
    }
}
