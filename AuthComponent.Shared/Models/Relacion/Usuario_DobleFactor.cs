using AuthComponent.Shared.Models.Catalogo;
using AuthComponent.Shared.Models.Seguridad;
using System.ComponentModel.DataAnnotations;

namespace AuthComponent.Shared.Models.Relacion
{
    public class Usuario_DobleFactor
    {
        [Key]
        public int Id { get; set; }

        // Clave Foránea y parte de la Clave Primaria Combinada
        public int UsuarioId { get; set; }
        public Usuarios? Usuario { get; set; }

        // Clave Foránea y parte de la Clave Primaria Combinada
        public int DobleFactorId { get; set; }
        public DobleFactor? TipoDobleFactor { get; set; }

        public string? Codigo { get; set; }

        public string? SecretKey { get; set; }

        public bool Confirmado { get; set; }

        public DateOnly? DtConfirmacion { get; set; }

        [Required(ErrorMessage = "La columna Activa es obligatoria")]
        public required bool Activa { get; set; } = true;
    }
}