using System.ComponentModel.DataAnnotations;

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

    public record GenenerarAccesoMultifactorRequest(
        string SessionToken,
        string FingerPrint,
        string ClientOrigin,
        string Nombre,
        string ApellidoPaterno,
        string ApellidoMaterno,
        string Correo
    );

    public record GenerarAccesoMultifactorResponse(
        string jsonSigned
    );

    public record ValidateMfaTokenRequest(
        string token
    );
}
