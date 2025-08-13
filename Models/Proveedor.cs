using System.ComponentModel.DataAnnotations;

namespace TIENDA.Models
{
    public class Proveedor
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        public string Descripcion { get; set; } = string.Empty;

        [StringLength(50)]
        public string Codigo { get; set; } = string.Empty;

        public bool Activo { get; set; } = true;
    }
}
