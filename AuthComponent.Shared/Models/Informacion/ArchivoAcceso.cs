using System.ComponentModel.DataAnnotations;

namespace AuthComponent.Shared.Models.Informacion
{
    public class ArchivoAcceso
    {
        [Key]
        public int Id { get; set; }
        public int ArchivoId { get; set; }
        public string Token { get; set; } = Guid.NewGuid().ToString("N");
        public DateTime FechaExpiracion { get; set; }
        public bool UnaSolaVista { get; set; }
        public bool Usado { get; set; }
        public string? DominioPermitido { get; set; }
        public string? ApiKey { get; set; }
        public DateTime DtCreacion { get; set; }
        public string? Publico { get; set; }
    }
}
