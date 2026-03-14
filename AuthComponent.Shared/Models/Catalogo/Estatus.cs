using System.ComponentModel.DataAnnotations;

namespace AuthComponent.Shared.Models.Catalogo
{
    public class Estatus
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El campo Nombre es requerido"), StringLength(80)]
        public required string Nombre { get; set; }

        [Required(ErrorMessage = "El campo Tipo es requerido"), StringLength(2)]
        public required string Tipo { get; set; }  // General (G), Ambiente (A), Servidor (S), Plataformas (P), etc.

        [StringLength(10)]
        public string? HexColor { get; set; }

        [Required(ErrorMessage = "El campo Activo es requerido")]
        public bool Activo { get; set; } = true;
    }
}