using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuthComponent.Shared.Models
{
    [Table("Cat_Archivo")]
    public class Cat_Archivo
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required(ErrorMessage = "La columna Nombre es obligatoria")]
        [StringLength(150, ErrorMessage = "La columna Nombre acepta máx. 150 caracteres")]
        public required string Nombre { get; set; }

        [StringLength(300, ErrorMessage = "La columna PathArchivo acepta máx. 300 caracteres")]
        public string PathArchivo { get; set; } = string.Empty;

        public int CarpetaId { get; set; }
        public virtual Cat_Carpeta Carpeta { get; set; }

        public DateTime DtCreacion { get; set; }
        public int UsuarioId { get; set; }

    }
}
