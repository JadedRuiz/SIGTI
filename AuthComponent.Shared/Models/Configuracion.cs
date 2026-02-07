using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuthComponent.Shared.Models
{
    [Table("Configuraciones")]
    public class Configuracion
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public required string Clave { get; set; }

        [Required]
        [StringLength(350)]
        public required string Valor { get; set; }

        public DateOnly FechaCreacion { get; set; } = new DateOnly();

        public bool Activo { get; set; } = true;

    }
}
