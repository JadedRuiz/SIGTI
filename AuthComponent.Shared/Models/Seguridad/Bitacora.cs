using System.ComponentModel.DataAnnotations;

namespace AuthComponent.Shared.Models.Seguridad
{
    public class Bitacora
    {
        [Key]
        public long Id { get; set; }

        [Required(ErrorMessage = "La columna IpPublica es obligatoria")]
        public required string IpPublica { get; set; }

        [Required(ErrorMessage = "La columna IpPrivada es obligatoria")]
        public required string IpPrivada { get; set; }

        [Required(ErrorMessage = "La columna Origen es obligatoria")]
        public required string Origen { get; set; }

        [Required(ErrorMessage = "La columna Cliente es obligatoria")]
        public required string Cliente { get; set; }

        public virtual ICollection<Det_BitacoraSesion> DetallesSesion { get; set; } = new List<Det_BitacoraSesion>();

    }
}