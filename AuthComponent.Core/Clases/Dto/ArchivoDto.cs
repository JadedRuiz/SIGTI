using Microsoft.AspNetCore.Http;

namespace AuthComponent.Core.Clases.Dto
{
    public class UploadRequest
    {        
        public int CarpetaId { get; set; }
        public IFormFile Archivo { get; set; } = default!;
    }
}
