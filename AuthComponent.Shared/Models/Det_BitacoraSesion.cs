using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuthComponent.Shared.Models
{
    [Table("Det_BitacoraSesion")]
    public class Det_BitacoraSesion
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)] // Generación automática de ID
        public long Id { get; set; }

        // FKs
        public long BitacoraId { get; set; }
        public Bitacora? Bitacora { get; set; }

        public int UsuarioId { get; set; }
        public Usuarios? Usuario { get; set; }

        public int PlataformaId { get; set; }
        public Plataformas? Plataforma { get; set; }

        public int PlataAuthId { get; set; }
        public PlataformasAuth? PlataformaAuth { get; set; }

        public string? Tipo { get; set; }
        public string? Token { get; set; }
        public string? Entrada { get; set; }
        public string? Respuesta { get; set; }
        public DateTime DtCreacion { get; set; } = DateTime.UtcNow;
    }
}