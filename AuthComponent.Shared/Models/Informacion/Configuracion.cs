using System.ComponentModel.DataAnnotations;

namespace AuthComponent.Shared.Models.Informacion
{
    public class Configuracion
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public required string Clave { get; set; }

        [Required]
        [StringLength(350)]
        public required string Valor { get; set; }

        public DateOnly FechaCreacion { get; set; } = DateOnly.FromDateTime(DateTime.Now);

        public bool Activo { get; set; } = true;

    }
}
