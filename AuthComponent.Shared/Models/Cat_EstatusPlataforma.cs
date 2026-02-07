using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuthComponent.Shared.Models
{
    [Table("Cat_Estatus_Plataforma")]
    public class Cat_EstatusPlataforma
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required, StringLength(50)]
        public required string Nombre { get; set; }

        [StringLength(10)]
        public string? HexColor { get; set; }
    }
}