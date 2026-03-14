using System.ComponentModel;

namespace AuthComponent.Shared.Clases
{
    public class clsEnum
    {
        public enum TipoPlataforma
        {
            [Description("RUPAY")]
            Rupay=0
        }

        public enum TipoTecnologia
        {
            [Description("Lenguaje")]
            L,

            [Description("Servidor")]
            SV,

            [Description("Base de Datos")]
            BD
        }
    }
}
