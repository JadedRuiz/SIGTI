using System;
using System.Collections.Generic;
using System.Text;

namespace AuthComponent.Shared.DTOs
{
    public class AmbienteDto
    {
        public int Id { get; set; }
        public string Ambiente { get; set; } = string.Empty;
        public string Dominio { get; set; } = string.Empty;
        public string IpServidor { get; set; } = string.Empty;
        public string TipoServidor { get; set; } = string.Empty;
        public string IpBaseDatos { get; set; } = string.Empty;
        public string TipoBaseDatos { get; set; } = string.Empty;
        public int EstatusId { get; set; }
        public string Estatus { get; set; } = string.Empty;
    }
}
