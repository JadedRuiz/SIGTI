using AuthComponent.Shared.Models.Informacion;
using System.ComponentModel.DataAnnotations;

namespace AuthComponent.Shared.Models.Seguridad
{
    public class UsuarioSesion
    {
        [Key]
        public int Id { set; get; }

        [Required]
        public int UsuarioId { set; get; }
        public virtual Usuarios Usuario { set; get; }

        [Required]
        public int PlataformaId { get; set; }

        public virtual Plataformas Plataforma { set; get; }

        public Guid Nonce { get; set; }
        public string Tipo { get; set; }     // "login", "multifactor"
        public DateTime Expira { get; set; }
        public DateTime CreadaEn { get; set; }
        public bool Activo { get; set; }
    }
}