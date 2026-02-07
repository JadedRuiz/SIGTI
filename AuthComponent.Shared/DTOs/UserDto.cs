using System;
using System.Collections.Generic;
using System.Text;

namespace AuthComponent.Shared.DTOs
{
    public class UserInfoDto
    {
        public required string Nombre { get; set; }
        public required List<string> Roles { get; set; }
        public required List<MenuDto> Menu { get; set; }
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
