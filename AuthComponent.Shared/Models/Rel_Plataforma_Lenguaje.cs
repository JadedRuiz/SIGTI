using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuthComponent.Shared.Models
{
    [Table("Rel_Plataforma_Lenguaje")]
    public class Rel_Plataforma_Lenguaje
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int LenguajeId { get; set; }
        [ForeignKey("LenguajeId")]
        public virtual Cat_Lenguaje Lenguaje { get; set; } = null!;

        public int PlataformaId { get; set; }
        [ForeignKey("PlataformaId")]
        public virtual Plataformas Plataforma { get; set; } = null!;
    }
}