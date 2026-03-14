using AuthComponent.Shared.Models.Catalogo;
using AuthComponent.Shared.Models.Informacion;
using System.ComponentModel.DataAnnotations;

namespace AuthComponent.Shared.Models.Relacion
{
    public class Plataforma_Ambiente
    {
        [Key]
        public int Id { get; set; }

        public int PlataformaId { get; set; }
        public virtual Plataformas Plataforma { get; set; } = null!;

        public int AmbienteId { get; set; }
        public virtual Ambientes Ambiente { get; set; } = null!;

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
        public virtual Estatus EstatusPlat { get; set;  } = null!;
    }
}