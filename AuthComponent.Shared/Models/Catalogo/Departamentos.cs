using System.ComponentModel.DataAnnotations;

namespace AuthComponent.Shared.Models.Catalogo
{
    public class Departamentos
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int DependenciaId { get; set; }
        public virtual Dependencias? Dependencia { get; set; }

        [Required, StringLength(150)]
        public required string Nombre { get; set; }

        [Required, StringLength(50)]
        public required string Siglas { get; set; }

        public bool Activo { get; set; } = true;
    }
}
