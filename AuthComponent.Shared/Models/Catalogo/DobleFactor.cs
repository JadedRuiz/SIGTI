using AuthComponent.Shared.Models.Relacion;
using AuthComponent.Shared.Models.Seguridad;
using System.ComponentModel.DataAnnotations;

namespace AuthComponent.Shared.Models.Catalogo
{
    public class DobleFactor
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "La columna Nombre es obligatoria")]
        [StringLength(70)]
        public required string Nombre { get; set; }

        [Required(ErrorMessage = "La columna Clave es obligatoria")]
        [StringLength(50)]
        public required string Clave { get; set; }

        [StringLength(350)]
        public string? Descripcion { get; set; }

        [Required(ErrorMessage = "La columna Activa es obligatoria")]
        public required bool Activo { get; set; } = true;

        // Propiedad de Navegación para la tabla de relación
        public ICollection<Usuario_DobleFactor>? Usuarios { get; set; }
    }
}