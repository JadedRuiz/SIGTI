using AuthComponent.Shared.Models.Catalogo;
using AuthComponent.Shared.Models.Seguridad;

namespace AuthComponent.Shared.Models.Relacion
{
    public class Usuario_Permiso
    {
        public int IdUsuario { get; set; }
        public Usuarios? Usuario { get; set; }
        public int IdPermiso { get; set; }
        public Permisos? Permiso { get; set; }
        public bool Activo { get; set; }
    }
}
