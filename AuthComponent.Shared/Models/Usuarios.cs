using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuthComponent.Shared.Models
{
    [Table("Usuarios")]
    public class Usuarios
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required(ErrorMessage = "La columna Nombres es obligatoria")]
        [StringLength(250, ErrorMessage = "La columna Nombres acepta máx. 250 caracteres")]
        public required string Nombres { get; set; }

        [StringLength(150, ErrorMessage = "La columna ApellidoPaterno acepta máx. 150 caracteres")]
        public string? ApellidoPaterno { get; set; }

        [StringLength(150, ErrorMessage = "La columna ApellidoMaterno acepta máx. 150 caracteres")]
        public string? ApellidoMaterno { get; set; }

        [Required(ErrorMessage = "La columna Correo es obligatoria")]
        [StringLength(150, ErrorMessage = "La columna Correo acepta máx. 150 caracteres")]
        public required string Correo { get; set; }

        [StringLength(100, ErrorMessage = "La columna Usuario acepta máx. 100 caracteres")]
        public string? Usuario { get; set; }

        [StringLength(100, ErrorMessage = "La columna Pwd acepta máx. 100 caracteres")]
        public string? Pwd { get; set; }

        [Required(ErrorMessage = "La columna PrimerLogin es obligatoria")]
        public required bool PrimerLogin { get; set; } = true;

        [Required(ErrorMessage = "La columna NoIntentos es obligatoria")]
        public required int NoIntentos { get; set; } = 0;

        [Required(ErrorMessage = "La columna bBloqueo es obligatoria")]
        public required bool bBloqueo { get; set; } = false;

        [Required(ErrorMessage = "La columna Activa es obligatoria")]
        public bool Activa { get; set; } = true;

        // Propiedades de Navegación
        public ICollection<Rel_Usuario_DobleFactor>? DobleFactores { get; set; }
        public ICollection<Det_BitacoraSesion>? Sesiones { get; set; }
    }
}