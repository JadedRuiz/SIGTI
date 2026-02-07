using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuthComponent.Shared.Models
{
    [Table("Plataformas")]
    public class Plataformas
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required, StringLength(200)]
        public required string Nombre { get; set; }

        [Required, StringLength(20)]
        public required string Siglas { get; set; }

        [StringLength(350)]
        public string? Descripcion { get; set; }

        [Required, StringLength(150)]
        public required string Responsable { get; set; }

        [Required, StringLength(100)]
        public required string CorreoResp { get; set; }

        [StringLength(50)]
        public string? AppKey { get; set; }

        [Required]
        public bool Activa { get; set; } = true;


        // Stack de lenguajes
        public virtual ICollection<Rel_Plataforma_Lenguaje>? Lenguajes { get; set; }

        // Configuración por ambientes (Dev, Prod, etc.)
        public virtual ICollection<Rel_Plataforma_Ambiente>? DetalleAmbientes { get; set; }

        // Su archivero dedicado
        public virtual ICollection<Cat_Carpeta>? Carpetas { get; set; }

        public ICollection<Det_BitacoraSesion>? Sesiones { get; set; }
        public ICollection<Rel_Plataforma_PlataformaAuth>? RelacionesPlatsAuth { get; set; }
    }
}