using System.ComponentModel.DataAnnotations;

namespace TIENDA.Models
{
    public class PrecioVenta
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "El precio de venta es obligatorio")]
        [Range(0, double.MaxValue, ErrorMessage = "El precio debe ser mayor a 0")]
        public decimal Precio { get; set; }
        
        public DateTime FechaAlta { get; set; } = DateTime.Now;
        
        public DateTime? FechaUltimaModificacion { get; set; }
        
        public bool Activo { get; set; } = true;
        
        // Relación con Producto
        public int ProductoId { get; set; }
        public virtual Producto? Producto { get; set; }
        
        // Relación con ListaPrecio
        public int ListaPrecioId { get; set; }
        public virtual ListaPrecio? ListaPrecio { get; set; }
        
        // Relación con Presentación (Bulto o Unidad)
        public int PresentacionId { get; set; }
        public virtual Presentacion? Presentacion { get; set; }
        
        // Propiedad calculada para utilidad
        public decimal Utilidad { get; set; }
    }
}
