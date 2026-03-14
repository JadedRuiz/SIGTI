using AuthComponent.Shared.Models.Informacion;
using System.ComponentModel.DataAnnotations;

namespace AuthComponent.Shared.Models.Catalogo
{
    public class Menus
    {
        [Key]
        public int Id { get; set; }
        public int IdPlataforma { get; set; }
        public Plataformas? Plataforma { get; set; }
        public int? IdPadre { get; set; }
        public Menus? Padre { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public string Tag { get; set; } = string.Empty;
        public string? Imagen { get; set; }
        public string? Icono { get; set; }
        public bool Activo { get; set; }

        public virtual ICollection<Menus>? Submenus { get; set; }
    }
}
