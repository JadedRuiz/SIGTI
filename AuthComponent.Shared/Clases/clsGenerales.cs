
namespace AuthComponent.Shared.Clases
{
    public class clsGenerales
    {
        // Generacion de codigo enviado por correo para validacion de usuario
        public string GenerateCode(int length)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            var random = new Random();
            return new string(Enumerable.Repeat(chars, length)
              .Select(s => s[random.Next(s.Length)]).ToArray());
        }
    }
}
