using AuthComponent.Shared.Models.Catalogo;
using AuthComponent.Shared.Models.Relacion;
using AuthComponent.Shared.Models.Seguridad;
using System.ComponentModel.DataAnnotations;

namespace AuthComponent.Shared.Models.Informacion
{
    public class Plataformas
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int DepartamentoId { get; set; }
        public virtual Departamentos? Departamento { get; set; }

        [Required, StringLength(200)]
        public required string Nombre { get; set; }

        [Required, StringLength(20)]
        public required string Siglas { get; set; }

        [StringLength(350)]
        public string? Descripcion { get; set; }

        [Required]
        public DateOnly FechaLiberacion { get; set; }

        [Required, StringLength(1)]
        public string Ambito { get; set; } = "I"; // I: INTERNA, E: EXTERNA, M: MIXTA

        [Required, StringLength(1)]
        public string Accesibilidad { get; set; } = "P"; // G: GUBERNAMENTAL, P: PUBLICA

        [Required, StringLength(3)]
        public string Tipo { get; set; } = "APW"; // APW: APLICACION WEB, APM: APLICACION MOVIL, API: SERVICIO WEB, OTR: OTRO


        [Required, StringLength(150)]
        public required string Responsable { get; set; }

        [Required, StringLength(100)]
        public required string CorreoResp { get; set; }

        public string? Enlace { get; set; }

        public string? CorreoEnlace { get; set; }

        public int? EnlaceDependenciaId { get; set; }
        public virtual Dependencias? EnlaceDependencia { get; set; }

        public string? Procedencia { get; set; }

        public string? Observaciones { get; set; }

        [StringLength(50)]
        public string? AppKey { get; set; }

        [Required]
        public bool Activa { get; set; } = true;


        // Stack de lenguajes
        public virtual ICollection<Plataforma_Tecnologia>? Tecnologias { get; set; }

        // Configuración por ambientes (Dev, Prod, etc.)
        public virtual ICollection<Plataforma_Ambiente>? DetalleAmbientes { get; set; }

        // Su archivero dedicado
        public virtual ICollection<Carpetas>? Carpetas { get; set; }
        public virtual ICollection<Usuario_Plataforma>? Usuarios { get; set; }
        public virtual ICollection<Det_BitacoraSesion>? Sesiones { get; set; }
        public virtual ICollection<Plataforma_PlataformaAuth>? PlataformasAuth { get; set; }
    }
}