namespace AuthComponent.Shared.Constants
{
    public class DiccionarioTipos
    {
        public static class TipoTecnologias
        {
            public static readonly Dictionary<string, string> Map = new()
            {
                { "", "Todos" },
                { "L", "Lenguaje" },
                { "SV", "Servidor" },
                { "BD", "Base de Datos" }
            };
        }
        public static class TipoEstatus
        {
            public static readonly Dictionary<string, string> Map = new()
            {
                { "", "Todos" },
                { "P", "Plataforma" },
                { "G", "General" }
            };
        }
    }
}
