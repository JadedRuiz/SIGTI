using AuthComponent.Shared.Models.Informacion;
using AuthComponent.Shared.Models.Seguridad;

namespace AuthComponent.Shared.Models.Relacion
{
    public class Usuario_Plataforma
    {
        public int IdUsuario { get; set; }
        public Usuarios? Usuario { get; set; }
        public int IdPlataforma { get; set; }
        public Plataformas? Plataforma { get; set; }
        public bool Activo { get; set; }
    }
}
