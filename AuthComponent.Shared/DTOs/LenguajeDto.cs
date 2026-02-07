using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AuthComponent.Shared.DTOs
{
    public class LenguajeDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public string Version { get; set; } = string.Empty;
        public string HexColor { get; set; } = string.Empty;
        public string PathIcon { get; set; } = string.Empty;
    }
    public class NuevoLenguajeRequest
    {
        [Required(ErrorMessage="El campo Nombre es obligatorio")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El campo Tipo es obligatorio")]
        public string Descripcion { get; set; } = string.Empty;

        public string HexColor { get; set; } = string.Empty;
        public int IconoId { get; set; }
        public string Version { get; set; } = string.Empty;        
    }
}
