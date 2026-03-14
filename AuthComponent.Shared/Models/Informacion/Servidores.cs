using AuthComponent.Shared.Models.Catalogo;
using System.ComponentModel.DataAnnotations;

namespace AuthComponent.Shared.Models.Informacion
{
    public class Servidores
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(50)]
        public required string Tipo { get; set; }

        [Required]
        public required int AmbienteId { get; set; }
        public virtual Ambientes? Ambiente { get; set; }

        [Required]
        public required int TecnologiaId { get; set; }
        public virtual Tecnologias? Tecnologia { get; set; }

        [Required]
        public required string Ip { get; set; }

        public int EstatusId { get; set; }
        public virtual Estatus? Estatus { get; set; }

        public bool Activo { get; set; } = true;

    }
}
