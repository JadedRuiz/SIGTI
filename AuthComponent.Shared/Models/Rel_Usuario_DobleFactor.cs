using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuthComponent.Shared.Models
{
    [Table("Rel_Usuario_DobleFactor")]
    public class Rel_Usuario_DobleFactor
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        // Clave Foránea y parte de la Clave Primaria Combinada
        public int UsuarioId { get; set; }
        public Usuarios? Usuario { get; set; }

        // Clave Foránea y parte de la Clave Primaria Combinada
        public int DobleFactorId { get; set; }
        public Cat_DobleFactor? Cat_DobleFactor { get; set; }

        public string? Codigo { get; set; }

        public DateOnly? DtConfirmacion { get; set; }

        [Required(ErrorMessage = "La columna Activa es obligatoria")]
        public required bool Activa { get; set; } = true;
    }
}