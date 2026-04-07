using AuthComponent.Shared.Models.Seguridad;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AuthComponent.Shared.Models.Log
{
    public class SessionLog
    {
        [Key]
        public int Id { get; set; }

        public int? UsuarioSesionId { get; set; }
        public UsuarioSesion? Sesion { get; set; }

        [Required]
        public string Accion {  get; set; }

        public bool Exitoso { get; set; }
        public string RazonFallo {  get; set; }
        public Guid Nonce {  get; set; }
        public DateTime CreadoEn { get; set; }
    }
}
