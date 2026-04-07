using AuthComponent.Shared.Models.Relacion;

namespace AuthComponent.Shared.DTOs
{
    public class FileExplorerDto
    {
        public int? IdPlataforma { get; set; }
        public bool IsPublic { get; set; } = false;

        /// <summary>
        /// 0 = Explorador tipo Windows (navegar, gestionar)
        /// 1 = Input file (seleccionar un archivo)
        /// </summary>
        public int Tipo { get; set; } = 0;

        /// <summary>Extensiones permitidas. Ej: ["jpg", "png", "pdf"]</summary>
        public List<string> Accept { get; set; } = new();
    }

    // ─── Carpetas ────────────────────────────────────────────────────────────────

    public class CarpetaDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public int? PadreId { get; set; }
        public int? PlataformaId { get; set; }
        public DateTime DtCreacion { get; set; }
        public bool Publico { get; set; }
        public bool Activo { get; set; }
        public List<CarpetaDto> SubCarpetas { get; set; } = new();
        public List<ArchivoExplorerDto> Archivos { get; set; } = new();
    }

    public class CrearCarpetaDto
    {
        public string Nombre { get; set; } = string.Empty;
        public int? PadreId { get; set; }
        public int? PlataformaId { get; set; }
        public bool Publico { get; set; }
    }

    public class UpdateCarpetaDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
    }

    // ─── Archivos ────────────────────────────────────────────────────────────────

    public class ArchivoExplorerDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string TipoArchivo { get; set; } = string.Empty;
        public long Tamaño { get; set; }
        public int CarpetaId { get; set; }
        public DateTime DtCreacion { get; set; }
        public int? UsuarioId { get; set; }
        public string? Url { get; set; }

        // Helpers UI
        public string TamañoFormateado => Tamaño switch
        {
            < 1024 => $"{Tamaño} B",
            < 1048576 => $"{Tamaño / 1024.0:F1} KB",
            < 1073741824 => $"{Tamaño / 1048576.0:F1} MB",
            _ => $"{Tamaño / 1073741824.0:F1} GB"
        };

        public string Icono => TipoArchivo.ToLower() switch
        {
            "jpg" or "jpeg" or "png" or "gif" or "webp" or "svg" => "\uEB9F",  // imagen
            "pdf" => "\uEA90",  // pdf
            "mp4" or "avi" or "mov" or "mkv" => "\uE8B2",  // video
            "mp3" or "wav" or "ogg" => "\uE8D6",  // audio
            "zip" or "rar" or "7z" => "\uE8B1",  // archivo comprimido
            "doc" or "docx" => "\uE8A5",  // word
            "xls" or "xlsx" => "\uE9F9",  // excel
            "ppt" or "pptx" => "\uE9BA",  // powerpoint
            _ => "\uE8A5",  // genérico
        };

        public bool EsImagen => TipoArchivo.ToLower() is "jpg" or "jpeg" or "png" or "gif" or "webp" or "svg";
    }

    // ─── Contenido de carpeta (respuesta API) ────────────────────────────────────

    public class CarpetaContenidoDto
    {
        public CarpetaDto Carpeta { get; set; } = new();
        public List<CarpetaDto> SubCarpetas { get; set; } = new();
        public List<ArchivoExplorerDto> Archivos { get; set; } = new();
    }

    // ─── URLs ────────────────────────────────────────────────────────────────────

    public class CrearUrlDto
    {
        public int Tipo { get; set; } // 0: Descarga, // 1: Previsualizacion
        public int ArchivoId { get; set; }
        public int? PlataformaAmbienteId { get; set; }
        public DateTime? Vigencia { get; set; }
        public bool UnaSolaVista { get; set; }
    }

    public class TokenPayload
    {
        public int FileId { get; set; }
        public DateTime? Exp { get; set; }
        public int Type { get; set; } // 0=download,1=preview
        public bool OneTime { get; set; }
        public string? Domain { get; set; }
    }

    public class UrlGeneradaDto
    {
        public string Url { get; set; } = string.Empty;
        public DateTime? Expiracion { get; set; }
        public bool EsPermanente { get; set; }
    }

    // ─── Subir archivo ───────────────────────────────────────────────────────────

    public class SubirArchivoDto
    {
        public int CarpetaId { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public long Tamaño { get; set; }
        public byte[] Contenido { get; set; } = Array.Empty<byte>();
    }

    // ─── Eliminar ────────────────────────────────────────────────────────────────

    public class EliminarArchivoDto
    {
        public int ArchivoId { get; set; }
    }

    public class EliminarCarpetaDto
    {
        public int CarpetaId { get; set; }
        public bool EliminarContenido { get; set; } = false;
    }

    // ─── Elemento unificado para la UI ───────────────────────────────────────────

    public enum TipoElemento { Carpeta, Archivo }

    public class ElementoExplorerDto
    {
        public TipoElemento Tipo { get; set; }
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public DateTime FechaCreacion { get; set; }
        public string? TipoArchivo { get; set; }
        public string? SizeFormateado { get; set; }
        public string Icono => Tipo == TipoElemento.Carpeta ? "\uE8B7" : ObtenerIcono();
        public bool EsImagen => TipoArchivo?.ToLower() is "jpg" or "jpeg" or "png" or "gif" or "webp";
        public string? Url { get; set; }
        public bool EsCarpeta => Tipo == TipoElemento.Carpeta;
        public bool EsArchivo => Tipo == TipoElemento.Archivo;

        private string ObtenerIcono() => TipoArchivo?.ToLower() switch
        {
            "jpg" or "jpeg" or "png" or "gif" or "webp" or "svg" => "\uEB9F",
            "pdf" => "\uEA90",
            "mp4" or "avi" or "mov" or "mkv" => "\uE8B2",
            "mp3" or "wav" or "ogg" => "\uE8D6",
            "zip" or "rar" or "7z" => "\uE8B1",
            "doc" or "docx" => "\uE8A5",
            "xls" or "xlsx" => "\uE9F9",
            _ => "\uE8A5",
        };

        // Factory methods
        public static ElementoExplorerDto DesdeCarpeta(CarpetaDto c) => new()
        {
            Tipo = TipoElemento.Carpeta,
            Id = c.Id,
            Nombre = c.Nombre,
            FechaCreacion = c.DtCreacion,
        };

        public static ElementoExplorerDto DesdeArchivo(ArchivoExplorerDto a) => new()
        {
            Tipo = TipoElemento.Archivo,
            Id = a.Id,
            Nombre = $"{a.Nombre}.{a.TipoArchivo}",
            FechaCreacion = a.DtCreacion,
            TipoArchivo = a.TipoArchivo,
            SizeFormateado = a.TamañoFormateado,
            Url = a.Url,
        };
    }
}