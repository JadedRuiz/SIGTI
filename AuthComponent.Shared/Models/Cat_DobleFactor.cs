using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuthComponent.Shared.Models
{
    [Table("Cat_DobleFactor")]
    public class Cat_DobleFactor
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required(ErrorMessage = "La columna Nombre es obligatoria")]
        [StringLength(50)]
        public required string Nombre { get; set; }

        [StringLength(350)]
        public string? Descripcion { get; set; }

        [Required(ErrorMessage = "La columna Activa es obligatoria")]
        public required bool Activa { get; set; } = true;

        // Propiedad de Navegación para la tabla de relación
        public ICollection<Rel_Usuario_DobleFactor>? Usuarios { get; set; }

        // Propiedad de Navegación para BitacoraSesion
        public ICollection<Bitacora>? Bitacoras { get; set; }
    }
}