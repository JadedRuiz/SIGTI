using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AuthComponent.Shared.DTOs
{
    public class CatalogosRequestDto
    {
        [Required(ErrorMessage = "El parametro Catalogo es Obligatorio")]
        public string Catalogo { get; set; } = string.Empty;

        [Required(ErrorMessage = "El parametro Page es Obligatorio")]
        public required int Page { get; set; } = 1;

        [Required(ErrorMessage = "El parametro Rows es Obligatorio")]
        public required int Rows { get; set; } = 10;

        public FiltersRequest? Filtros { get; set; }

        public string? Search { get; set; } = string.Empty;
    }

    public class FiltersRequest
    {
        public string Tipo { get; set; }
    }

    public class CatalogoRequestDto
    {
        [Required(ErrorMessage = "El parametro Catalogo es Obligatorio")]
        public string Catalogo { get; set; } = string.Empty;

        public CatalogosDto Data { get; set; }
    }

    public class CatalogoResponseDto
    {
        public List<string> Columnas { get; set; } = new();
        public ObservableCollection<CatalogosDto> Data { get; set; } = new();
        public int Total { get; set; } = 0;
        public int Page { get; set; }
        public int Rows { get; set; }
    }

    public class CatalogoFormParams
    {
        public string Catalogo { get; set; } = string.Empty;
        public CatalogosDto? Item { get; set; }
        public Action<CatalogosDto>? OnGuardado { get; set; }
    }

    public class CatalogosDto
    {
        public int Id { get; set; }
        public string? Nombre { get; set; }
        public string? Descripcion { get; set; }
        public string? Siglas { get; set; }
        public string? Tipo { get; set; }
        public string? sTipo { get; set; }
        public string? Clave { get; set; }
        public string? Version { get; set; }
        public string? HexColor { get; set; }
        public ArchivoDto? Image { get; set; }
        public bool Activo { get; set; }
    }

    public class ArchivoDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;

    }
}
