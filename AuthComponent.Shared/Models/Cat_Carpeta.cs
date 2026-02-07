using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuthComponent.Shared.Models
{
    [Table("Cat_Carpeta")]
    public class Cat_Carpeta
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required, StringLength(150)]
        public required string Nombre { get; set; }

        public int? PadreId { get; set; }
        [ForeignKey("PadreId")]
        public virtual Cat_Carpeta? Padre { get; set; }

        public int? PlataformaId { get; set; }
        public virtual Plataformas? Plataforma { get; set; }

        public virtual ICollection<Cat_Carpeta> Subcarpetas { get; set; } = new List<Cat_Carpeta>();
        public virtual ICollection<Cat_Archivo> Archivos { get; set; } = new List<Cat_Archivo>();

        public DateTime DtCreacion { get; set; } = DateTime.Now;
    }
}
