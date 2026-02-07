using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Text;
using System.Text.Json.Nodes;

namespace AuthComponent.Shared.DTOs
{
    public class ValidateTokenRequest
    {
        public required string Token { get; set; }
    }

    public class LoginRequest
    {
        [Required(ErrorMessage = "El parámetro Usuario no fue recibido")]
        public string? Usuario { get; set; }

        [Required(ErrorMessage = "El parámetro Password no fue recibido")]
        public string? Password { get; set; }

        [Required(ErrorMessage = "El parámetro PlatAuthId no fue recibido")]
        public int? PlatAuthId { get; set; }

        [Required(ErrorMessage = "El parámetro AppKey no fue recibido")]
        public string? AppKey { get; set; }

        public string? Tipo { get; set; } = "WebService";
    }

    public class LoginDto
    {
        public required string UrlReturn { get; set; }
        public required string Token { get; set; }

    }
}
