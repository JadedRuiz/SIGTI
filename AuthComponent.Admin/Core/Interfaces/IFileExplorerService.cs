using AuthComponent.Shared.DTOs;
using AuthComponent.Shared.Models.Catalogo;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AuthComponent.Admin.Core.Interfaces
{
    public interface IFileExplorerService
    {
        // ─── Carpetas ─────────────────────────────────────────────────────────────
        Task<GeneralResponse<CarpetaDto>> GetCarpetasRaizAsync(int? plataformaId, bool soloPublicas);
        Task<GeneralResponse<CarpetaDto>> GetContenidoCarpetaAsync(int carpetaId);
        Task<GeneralResponse<CarpetaDto>> CrearCarpetaAsync(CrearCarpetaDto dto);
        Task<GeneralResponse<string>> EliminarCarpetaAsync(EliminarCarpetaDto dto);

        // ─── Archivos ─────────────────────────────────────────────────────────────
        Task<GeneralResponse<ArchivoExplorerDto>> SubirArchivoAsync(SubirArchivoDto dto);
        Task<GeneralResponse<string>> EliminarArchivoAsync(EliminarArchivoDto dto);

        // ─── URLs ─────────────────────────────────────────────────────────────────
        Task<GeneralResponse<UrlGeneradaDto>> GenerarUrlAsync(CrearUrlDto dto);
    }
}