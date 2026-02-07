using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuthComponent.Shared.Models
{
    [Table("Cat_Lenguaje")]
    public class Cat_Lenguaje
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required, StringLength(100)]
        public required string Nombre { get; set; }

        [StringLength(250)]
        public string? Descripcion { get; set; }

        [StringLength(10)]
        public string? HexColor { get; set; }

        public int? IconoId { get; set; }

        [StringLength(20)]
        public string? Version { get; set; }

        public virtual ICollection<Rel_Plataforma_Lenguaje>? Plataformas { get; set; }
    }
}