using System.ComponentModel.DataAnnotations;

namespace TIENDA.Models
{
    public class ListaPrecio
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "El nombre de la lista es obligatorio")]
        [StringLength(100, ErrorMessage = "El nombre no puede exceder 100 caracteres")]
        public string Nombre { get; set; } = string.Empty;
        
        [StringLength(500)]
        public string? Descripcion { get; set; }
        
        [Required(ErrorMessage = "El porcentaje de utilidad es obligatorio")]
        [Range(0, 1000, ErrorMessage = "El porcentaje debe estar entre 0 y 1000")]
        public decimal PorcentajeUtilidad { get; set; }
        
        public bool Activo { get; set; } = true;
        
        public DateTime FechaAlta { get; set; } = DateTime.Now;
        
        public DateTime? FechaUltimaModificacion { get; set; }
        
        // Relación con PreciosVenta
        public virtual ICollection<PrecioVenta> PreciosVenta { get; set; } = new List<PrecioVenta>();
    }
}
