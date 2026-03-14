using AuthComponent.Shared.Models.Informacion;
using AuthComponent.Shared.Models.Relacion;
using System.ComponentModel.DataAnnotations;

namespace AuthComponent.Shared.Models.Catalogo
{
    public class Tecnologias
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El campo Nombre es requerido"), StringLength(100)]
        public required string Nombre { get; set; }

        [Required(ErrorMessage = "El campo Tipo es requerido"), StringLength(5)]
        public required string Tipo { get; set; }

        [StringLength(10)]
        public string? HexColor { get; set; }

        public int? ArchivoId { get; set; }

        [Required(ErrorMessage = "El campo Version es requerido"), StringLength(20)]
        public required string Version { get; set; }

        [Required(ErrorMessage = "El campo Activo es requerido")]
        public bool Activo { get; set; }

        public virtual ICollection<Plataforma_Tecnologia>? Plataformas { get; set; }

        public virtual ICollection<Servidores>? Servidores { get; set; }
    }
}