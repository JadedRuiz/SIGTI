using AuthComponent.Core.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace AuthComponent.ViewerService.Controllers
{
    [ApiController]
    [Route("viewer/v1")]
    public class FileController (
            IFileAccessService _service
    ) : ControllerBase
    {

        [HttpGet("preview/{token}")]
        public async Task<IActionResult> Preview(string token)
            => await _service.GetFile(token, preview: true, Request);

        [HttpGet("download/{token}")]
        public async Task<IActionResult> Download(string token)
            => await _service.GetFile(token, preview: false, Request);
    }
}
