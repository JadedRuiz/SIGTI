using AuthComponent.Shared.Models;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Nodes;

namespace AuthComponent.Shared.DTOs
{
    // ==================================================================
    // DTO´s Plataformas
    // ==================================================================
    public class PlataformasDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Siglas { get; set; } = string.Empty;
        public string Lenguajes { get; set; } = string.Empty;
        public List<AmbienteDto>? Ambientes { get; set; }
        public bool Activa { get; set; } = false;
    }

    public class PlataformasRequest
    {
        [Required(ErrorMessage = "El parametro Page es Obligatorio")]
        public required int Page { get; set; } = 1;

        [Required(ErrorMessage = "El parametro Rows es Obligatorio")]
        public required int Rows { get; set; } = 10;

        public string? Search {  get; set; } = string.Empty;
        public int? EstatusId { get; set; }
        public int? LenguajeId { get; set; }
        public int? AmbienteId { get; set; }
    } 

    public class NuevaPlataformaRequest
    {
        [Required(ErrorMessage = "El parámetro Nombre no fue recibido")]
        public string? Nombre { get; set; }

        [Required(ErrorMessage = "El parámetro Siglas no fue recibido")]
        public string? Siglas { get; set; }

        [Required(ErrorMessage = "El parámetro Responsable no fue recibido")]
        public string? Responsable { get; set; }

        [Required(ErrorMessage = "El parámetro CorreoResp no fue recibido")]
        public string? Correo { get; set; }

        [StringLength(350, ErrorMessage = "El parámetro Descripción acepta máx. 350 caracteres")]
        public string? Descripcion { get; set; }

        public List<AmbienteDto>? Ambientes { get; set; }
        public List<int>? Lenguajes { get; set; }
    }

    // ==================================================================
    // DTO´s PlataformasAuth
    // ==================================================================
    public class RupayResponseDto
    {
        public JsonNode? Respuesta { get; set; }
        public bool lError { get; set; }
        public string? sCodigo { get; set; }
        public string? cError { get; set; }
    }

    // ==================================================================
    // DTO´s Capa de Seguridad
    // ==================================================================
    public class SeguridadResponseDto
    {
        public JsonNode? Respuesta { get; set; }
        public bool lError { get; set; }
        public string? cError { get; set; }
    }

    public class SeguridadValidadorResponseDto
    {
        public string? respuesta { get; set; }
        public bool lError { get; set; }
        public int? iError { get; set; }
    }
}
