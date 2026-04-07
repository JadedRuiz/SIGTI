using System.ComponentModel.DataAnnotations;

namespace AuthComponent.Shared.Models.Seguridad
{
    public class Sesiones
    {
        [Key]
        public int Id { get; set; }
        public int AccesoId { get; set; }
        public Accesos Acceso { get; set; }
        public string Nonce { get; set; }
        public string? Fingerprint { get; set; }
        public required DateTime Expira { get; set; }
        public required DateTime CreadaEn { get; set; }
    }
}
