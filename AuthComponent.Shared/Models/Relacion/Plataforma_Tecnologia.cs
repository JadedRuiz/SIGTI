using AuthComponent.Shared.Models.Catalogo;
using AuthComponent.Shared.Models.Informacion;
using System.ComponentModel.DataAnnotations;

namespace AuthComponent.Shared.Models.Relacion
{
    public class Plataforma_Tecnologia
    {
        [Key]
        public int Id { get; set; }

        public int TecnologiaId { get; set; }
        public virtual Tecnologias Tecnologia { get; set; } = null!;

        public int PlataformaId { get; set; }
        public virtual Plataformas Plataforma { get; set; } = null!;
    }
}