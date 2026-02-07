using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuthComponent.Shared.Models
{
    [Table("PlataformasAuth")]
    public class PlataformasAuth
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required(ErrorMessage = "La columna Nombre es obligatoria")]
        [StringLength(150)]
        public required string Nombre { get; set; }

        [Required(ErrorMessage = "La columna Siglas es obligatoria")]
        [StringLength(20)]
        public required string Siglas { get; set; }

        [StringLength(350, ErrorMessage = "La columna Descripción acepta máx. 350 caracteres")]
        public string? Descripcion { get; set; }

        [Required(ErrorMessage = "La columna Responsable es obligatoria")]
        [StringLength(150, ErrorMessage = "La columna Responsable acepta máx. 150 caracteres")]
        public required string Responsable { get; set; }

        [Required(ErrorMessage = "La columna CorreoResp es obligatoria")]
        [StringLength(100, ErrorMessage = "La columna CorreoResp acepta máx. 100 caracteres")]
        public required string CorreoResp { get; set; }

        [StringLength(150, ErrorMessage = "La columna WebService acepta máx. 150 caracteres")]
        public string? WebService { get; set; }

        [StringLength(150, ErrorMessage = "La columna Metodo acepta máx. 150 caracteres")]
        public string? Metodo { get; set; }

        [StringLength(150, ErrorMessage = "La columna Parametros acepta máx. 150 caracteres")]
        public string? Parametros { get; set; }

        [Required(ErrorMessage = "La columna bInterna es obligatoria")]
        public required bool bInterna { get; set; } = false;

        [Required(ErrorMessage = "La columna DtCreacion es obligatoria")]
        public DateOnly DtCreacion { get; set; } = new DateOnly();

        [Required(ErrorMessage = "La columna Activo es obligatoria")]
        public required bool Activo { get; set; } = true;

        // Propiedad de Navegación para la tabla de relación
        public ICollection<Rel_Plataforma_PlataformaAuth>? RelacionesPlataforma { get; set; }
    }
}
