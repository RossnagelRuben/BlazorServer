using System.ComponentModel.DataAnnotations;

namespace TIENDA.Models
{
    public class CodigoBarras
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "El código de barras es obligatorio")]
        [StringLength(50, ErrorMessage = "El código de barras no puede exceder 50 caracteres")]
        public string Codigo { get; set; } = string.Empty;
        
        public string? Descripcion { get; set; }
        
        public bool Activo { get; set; } = true;
        
        public DateTime FechaAlta { get; set; } = DateTime.Now;
        
        // Relación con Producto
        public int ProductoId { get; set; }
        public virtual Producto? Producto { get; set; }
        
        // Relación con Presentación (Bulto o Unidad)
        public int? PresentacionId { get; set; }
        public virtual Presentacion? Presentacion { get; set; }
    }
}
