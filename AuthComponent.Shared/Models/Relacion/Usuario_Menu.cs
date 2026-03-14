using AuthComponent.Shared.Models.Catalogo;
using AuthComponent.Shared.Models.Seguridad;

namespace AuthComponent.Shared.Models.Relacion
{
    public class Usuario_Menu
    {
        public int IdUsuario { get; set; }
        public Usuarios? Usuario { get; set; }
        public int IdMenu { get; set; }
        public Menus? Menu { get; set; }
        public bool Activo { get; set; }
    }
}
