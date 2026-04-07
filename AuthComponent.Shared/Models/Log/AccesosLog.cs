using AuthComponent.Shared.Models.Catalogo;
using AuthComponent.Shared.Models.Seguridad;
using System.ComponentModel.DataAnnotations;

namespace AuthComponent.Shared.Models.Log
{
    public class AccesosLog
    {
        [Key]
        public int Id { get; set; }

        public string? PublicId { get; set; }

        public int? SesionId { get; set; }
        public Sesiones? Sesion { get; set; }

        [Required]
        [StringLength(50)]
        public required string Accion { get; set; }

        public int? ComponenteId { get; set; }
        public Componentes? Componente { get; set; }

        [Required]
        public required bool Exitoso { get; set; }

        [StringLength(255)]
        public string? RazonFallo { get; set; }

        [Required]
        public required DateTime CreadoEn { get; set; }
    }
}
