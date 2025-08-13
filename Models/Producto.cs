using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TIENDA.Models
{
    public class Producto
    {
        public Producto()
        {
            PreciosVenta = new List<PrecioVenta>();
            Proveedores = new List<ProveedorProducto>();
            CodigosBarras = new List<CodigoBarras>();
        }
        
        public int Id { get; set; }

        [Required(ErrorMessage = "La descripción larga es obligatoria")]
        public string DescripcionLarga { get; set; } = string.Empty;

        [StringLength(100)]
        public string DescripcionCorta { get; set; } = string.Empty;

        [StringLength(50)]
        public string CodigoFabrica { get; set; } = string.Empty;

        public string Observaciones { get; set; } = string.Empty;

        [Column(TypeName = "varchar(max)")]
        public string ImagenBase64 { get; set; } = string.Empty;

        public int DiasVencimiento { get; set; }

        // Precios y costos
        public decimal PrecioCompra { get; set; }
        public decimal PorcentajeCostos { get; set; }
        public decimal CostoReal { get; set; }

        // Presentaciones - Nuevo sistema
        public int? PresentacionBultoId { get; set; }
        public int? PresentacionUnidadId { get; set; }

        // Presentaciones - Sistema anterior (mantener para compatibilidad)
        public int? PresentacionCompraId { get; set; }
        public int? PresentacionVentaId { get; set; }

        // Clasificaciones
        public int? ClasificacionId { get; set; }
        public int? MarcaId { get; set; }
        public int? RubroFamiliaId { get; set; }
        public int? TipoId { get; set; }

        // Control de stock
        public bool ControlaStock { get; set; }
        public bool Inhabilitado { get; set; }

        // Fechas
        public DateTime FechaAlta { get; set; } = DateTime.Now;
        public DateTime? FechaUltimaModificacion { get; set; }

        // Impuestos
        public string Impuestos { get; set; } = "21";

        // Navegación - Nuevo sistema
        [ForeignKey("PresentacionBultoId")]
        public virtual Presentacion? PresentacionBulto { get; set; }

        [ForeignKey("PresentacionUnidadId")]
        public virtual Presentacion? PresentacionUnidad { get; set; }

        // Navegación - Sistema anterior
        [ForeignKey("PresentacionCompraId")]
        public virtual Presentacion? PresentacionCompra { get; set; }

        [ForeignKey("PresentacionVentaId")]
        public virtual Presentacion? PresentacionVenta { get; set; }

        [ForeignKey("ClasificacionId")]
        public virtual Clasificacion? Clasificacion { get; set; }

        [ForeignKey("MarcaId")]
        public virtual Marca? Marca { get; set; }

        [ForeignKey("RubroFamiliaId")]
        public virtual RubroFamilia? RubroFamilia { get; set; }

        [ForeignKey("TipoId")]
        public virtual Tipo? Tipo { get; set; }

        public virtual ICollection<PrecioVenta> PreciosVenta { get; set; }
        public virtual ICollection<ProveedorProducto> Proveedores { get; set; }
        public virtual ICollection<CodigoBarras> CodigosBarras { get; set; }
    }

    public class ProveedorProducto
    {
        public int Id { get; set; }
        public int ProductoId { get; set; }
        public int ProveedorId { get; set; }
        public decimal PrecioCosto { get; set; }
        public DateTime? UltimaCompra { get; set; }
        public string CodigoProveedor { get; set; } = string.Empty;
        public bool EsPrincipal { get; set; }

        [ForeignKey("ProductoId")]
        public virtual Producto? Producto { get; set; }

        [ForeignKey("ProveedorId")]
        public virtual Proveedor? Proveedor { get; set; }
    }
}
