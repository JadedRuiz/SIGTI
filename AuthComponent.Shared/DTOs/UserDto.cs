namespace AuthComponent.Shared.DTOs
{
    public class UserDto
    {
        public required string Nombre { get; set; }
        public string Correo { get; set; } = string.Empty;
        public required List<string> Permisos { get; set; }
        public required List<MenuDto> Menu { get; set; }

        public class RegisterRequest
        {
            public required int TipoUsuario { get; set; }   // 1: Usuario Interno, 2: Administrador, 3: Externo
            public List<UsuarioPlataformasDto> PlataformasList { get; set; } = new(); // Solo para usuarios de tipo Administrador
            public string? Nombres { get; set; } = string.Empty;
            public string? ApellidoPaterno { get; set; } = string.Empty;
            public string? ApellidoMaterno { get; set; } = string.Empty;
            public required string Correo { get; set; } = string.Empty;
            public string Usuario { get; set; } = string.Empty;
            public required string Pwd { get; set; } = string.Empty;
        }

        public class UpdateRequest
        {
            public int Id { get; set; }
            public string? Nombres { get; set; } = string.Empty;
            public string? ApellidoPaterno { get; set; } = string.Empty;
            public string? ApellidoMaterno { get; set; } = string.Empty;
            public string Correo { get; set; } = string.Empty;
            public string Usuario { get; set; } = string.Empty;
            public string? Pwd { get; set; } = null;
            public bool ResetPassword { get; set; } = false;
            public bool bBloqueo { get; set; }
            public bool Activo { get; set; }
        }

        public class UserPlataformRequest
        {
            public int IdUsuario { get; set; }
            public UsuarioPlataformasDto Plataforma { get; set; } = new();
        } 

        public class UsuarioPlataformasDto
        {
            public int IdPlataforma { get; set; }
            public List<ItemIdDto> Menus { get; set; } = new();
            public List<ItemIdDto> Permisos { get; set; } = new();
        }

        public class ItemIdDto
        {
            public int Id { get; set; }
        }
    }

    public class MenuDto
    {
        public string Image { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Tag { get; set; } = string.Empty;
        public string? Icon { get; set; }
        public List<MenuDto> SubMenu { get; set; } = new();
    }
}
