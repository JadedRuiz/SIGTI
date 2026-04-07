using System.ComponentModel.DataAnnotations;

namespace AuthComponent.Shared.Models.Seguridad
{
    public class Accesos
    {
        [Key]
        public int Id { get; set; }

        public required Guid PublicId { get; set; }

        [StringLength(100)]
        public string AppKey { get; set; }

        [StringLength(255)]
        public string Dominio { get; set; }

        public DateTime Vigencia { get; set; }

        [StringLength(20)]
        public string Tier { get; set; } = "standard";

        public bool Activo { get; set; }

        public DateTime CreadoEn { get; set; }
    }
}
