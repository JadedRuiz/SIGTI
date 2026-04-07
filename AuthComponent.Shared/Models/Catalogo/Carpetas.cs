using AuthComponent.Shared.Models.Informacion;
using System.ComponentModel.DataAnnotations;

namespace AuthComponent.Shared.Models.Catalogo
{
    public class Carpetas
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(150)]
        public required string Nombre { get; set; }

        [Required, StringLength(250)]
        public required string RutaRelativa { get; set; }

        public int? PadreId { get; set; }
        public virtual Carpetas? Padre { get; set; }

        public int? PlataformaId { get; set; }
        public virtual Plataformas? Plataforma { get; set; }

        public virtual ICollection<Carpetas> Subcarpetas { get; set; } = new List<Carpetas>();
        public virtual ICollection<Archivos> Archivos { get; set; } = new List<Archivos>();

        public DateTime DtCreacion { get; set; }

        public bool Publico { get; set; } = false;

        public bool Activo { get; set; } = true;
    }
}
