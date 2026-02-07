using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuthComponent.Shared.Models
{
    [Table("Bitacora")]
    public class Bitacora
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)] // Generación automática de ID
        public long Id { get; set; }

        [Required(ErrorMessage = "La columna IpPublica es obligatoria")]
        public required string IpPublica { get; set; }

        [Required(ErrorMessage = "La columna IpPrivada es obligatoria")]
        public required string IpPrivada { get; set; }

        [Required(ErrorMessage = "La columna Origen es obligatoria")]
        public required string Origen { get; set; }

        [Required(ErrorMessage = "La columna Cliente es obligatoria")]
        public required string Cliente { get; set; }
    }
}