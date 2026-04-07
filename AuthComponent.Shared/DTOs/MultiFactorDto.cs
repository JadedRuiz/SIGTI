using System;
using System.Collections.Generic;
using System.Text;

namespace AuthComponent.Shared.DTOs
{
    public record Obtener2FAHabilitadosRequest(string Access);

    public record ObtenerDatosSesionRequest(string Access);
    public class ObtenerDatosSesionResponse 
    {
        public string Plataforma { get; set; } 
        public string Nombre { get; set; }
        public string Correo { get; set; }
        public List<UserMultifactors> DobleFactores { get; set; } 
    };
    public class UserMultifactors 
    {
        public string Clave { get; set; }
        public bool Habilitado { get; set; }
    }

    public record GenerarDesafio2FA(string Clave, string Access);

}
