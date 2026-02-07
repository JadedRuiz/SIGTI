using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuthComponent.Shared.Models
{
    [Table("Rel_Plataforma_Ambiente")]
    public class Rel_Plataforma_Ambiente
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int PlataformaId { get; set; }
        [ForeignKey("PlataformaId")]
        public virtual Plataformas Plataforma { get; set; } = null!;

        public int AmbienteId { get; set; }
        [ForeignKey("AmbienteId")]
        public virtual Cat_Ambiente Ambiente { get; set; } = null!;

        [StringLength(255)]
        public string? Dominio { get; set; }

        [StringLength(50)]
        public string? IpServidor { get; set; }

        [StringLength(150)]
        public string? TipoServidor { get; set; }

        [StringLength(50)]
        public string? IpBaseDatos { get; set; }

        [StringLength(150)]
        public string? TipoBaseDatos { get; set; }

        public int EstatusId { get; set; }
        [ForeignKey("EstatusId")]
        public virtual Cat_EstatusPlataforma EstatusPlat { get; set;  } = null!;
    }
}