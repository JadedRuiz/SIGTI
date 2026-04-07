using System.ComponentModel.DataAnnotations;

namespace AuthComponent.Shared.Models.Catalogo
{
    public class Componentes
    {
        [Key]
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public string Clave { get; set; }      // ← esta es tu "WidgetId" del flujo
        public string Tipo { get; set; } = string.Empty; // 'widget' | 'service'
        public bool Activo { get; set; }
        public DateTime CreadoEn { get; set; }
    }
}
