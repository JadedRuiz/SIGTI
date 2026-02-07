using AuthComponent.Shared.Constants;
using System.Text.Json.Nodes;

namespace AuthComponent.Shared.DTOs
{
    public class GeneralResponse<T>
    {
        public bool Success { get; set; }
        public string? Code { get; set; }
        public string? Message { get; set; }
        public T? Data { get; set; }

        public static GeneralResponse<T> Failure(MensajeInfo error)
        {
            return new GeneralResponse<T>()
            {
                Success = false,
                Message = error.Message,
                Code = error.Code,
            };
        }

        public static GeneralResponse<T> Ok(T data, string message = "Operación exitosa")
        {
            return new GeneralResponse<T>()
            {
                Success = true,
                Message = message,
                Data = data
            };
        }
    }

    public class PagedResult<T>
    {
        public List<T> Data { get; set; } = new();
        public int TotalRecords { get; set; }
        public int Page { get; set; }
        public int Rows { get; set; }
    }
    
    public class CatResult
    {
        public string Catalogo { get; set; } = string.Empty;
        public List<ComboBox>? Data { get; set; } = new();
    }

    public class CatResult<T>
    {
        public string Catalogo { get; set; } = string.Empty;
        public List<T>? Data { get; set; } = new();
    }

    public class ComboBox
    {
        public int Value { get; set; }
        public string Key { get; set; } = string.Empty;
    }

}
