using AuthComponent.Shared.DTOs;

namespace AuthComponent.Core.Interfaces.Services
{
    public interface IArchivoService
    {
        public Task<GeneralResponse<CarpetaDto>> GetRootFolderAsync(int? plataformaId, bool soloPublicas);
        public Task<GeneralResponse<CarpetaDto>> GetFolderContentAsync(int carpetaId);
        public Task<GeneralResponse<CarpetaDto>> CreateFolderAsync(CrearCarpetaDto request);
        public Task<GeneralResponse<ArchivoExplorerDto>> UploadFileAsync(SubirArchivoDto request);
        public Task<GeneralResponse<object>> CreateUrlAsync(CrearUrlDto request);
    }
}
