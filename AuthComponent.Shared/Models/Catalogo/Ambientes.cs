using System.ComponentModel.DataAnnotations;

namespace AuthComponent.Shared.Models.Catalogo
{
    public class Ambientes
    {
        [Key]
        public int Id { get; set; }

        [Required (ErrorMessage = "El campo Nombre es requerido"), StringLength(150)]
        public required string Nombre { get; set; }

        [Required (ErrorMessage = "El campo Siglas es requerido"), StringLength(20)]
        public string? Siglas { get; set; }

        [StringLength(10)]
        public string? HexColor { get; set; }

        [Required(ErrorMessage = "El campo Activo es requerido")]
        public bool Activo { get; set; } = true;
    }
}