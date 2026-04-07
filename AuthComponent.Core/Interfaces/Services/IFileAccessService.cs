using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AuthComponent.Core.Interfaces.Services
{
    public interface IFileAccessService
    {
        public Task<IActionResult> GetFile(string token, bool preview, HttpRequest request);
    }
}
