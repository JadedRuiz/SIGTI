using AuthComponent.Shared.Models.Catalogo;
using AuthComponent.Shared.Models.Seguridad;
using System.ComponentModel.DataAnnotations;

namespace AuthComponent.Shared.Models.Relacion
{
    public class AccesoComponente
    {
        [Key]
        public int Id { get; set; }

        public int AccesoId { get; set; }
        public Accesos Acceso { get; set; }

        public int ComponenteId { get; set; }
        public Componentes Componente { get; set; }

        public bool PermisoRead { get; set; }
        public bool PermisoWrite { get; set; }
        public bool PermisoAdmin { get; set; }
    }
}
