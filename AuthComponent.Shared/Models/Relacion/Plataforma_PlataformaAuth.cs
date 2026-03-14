using AuthComponent.Shared.Models.Informacion;
using System.ComponentModel.DataAnnotations;

namespace AuthComponent.Shared.Models.Relacion
{
    public class Plataforma_PlataformaAuth
    {
        [Key]
        public int Id { get; set; }

        public int PlataformaId { get; set; }
        public Plataformas? Plataformas { get; set; }

        public int PlataformaAuthId { get; set; }
        public PlataformasAuth? PlataformaAuth { get; set; }

        [Required(ErrorMessage = "La columna bDobleFactor es obligatoria.")]
        public required bool bDobleFactor { get; set; } = true;

        [StringLength(350, ErrorMessage = "La columna UrlRetorno acepta máx. 350 caracteres")]
        public string? UrlRetorno { get; set; }

        [StringLength(350, ErrorMessage = "La columna UrlError acepta máx. 350 caracteres")]
        public string? UrlError { get; set; }

        [Required(ErrorMessage = "La columna Tipo es obligatoria")]
        public required int Tipo { get; set; } = 0;

        [Required(ErrorMessage = "La columna Activa es obligatoria.")]
        public required bool Activa { get; set; } = true;
    }
}