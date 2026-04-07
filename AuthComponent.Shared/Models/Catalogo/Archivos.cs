using AuthComponent.Shared.Models.Informacion;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuthComponent.Shared.Models.Catalogo
{
    public class Archivos
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "La columna Nombre es obligatoria")]
        [StringLength(150, ErrorMessage = "La columna Nombre acepta máx. 150 caracteres")]
        public required string Nombre { get; set; }

        [Required(ErrorMessage = "La columna RutaFisica es obligatoria")]
        [StringLength(250, ErrorMessage = "La columna RutaFisica acepta máx. 250 caracteres")]
        public required string RutaFisica { get; set; }

        [StringLength(50, ErrorMessage = "La columna TipoArchivo acepta máx. 50 caracteres")]
        public string TipoArchivo { get; set; } = string.Empty;

        public string Tamaño { get; set; } = string.Empty;

        public int CarpetaId { get; set; }
        public virtual Carpetas Carpeta { get; set; }

        public DateTime DtCreacion { get; set; }
        public int UsuarioId { get; set; }
        public bool Activo { get; set; }

    }
}
