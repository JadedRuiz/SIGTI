using System.ComponentModel.DataAnnotations;

namespace AuthComponent.Shared.Models.Catalogo
{
    public class Dependencias
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El campo Nombre es requerido"), StringLength(150)]
        public required string Nombre { get; set; }

        [Required(ErrorMessage = "El campo Siglas es requerido"), StringLength(50)]
        public required string Siglas { get; set; }

        [Required(ErrorMessage = "El campo Activo es requerido")]
        public bool Activo { get; set; } = true;
    }
}
