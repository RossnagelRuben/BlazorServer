using System.ComponentModel.DataAnnotations;

namespace TIENDA.Models
{
    public class Marca
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "La Descripcion es obligatoria")]
        [StringLength(100)]
        public string Descripcion { get; set; } = string.Empty;

        public bool Activo { get; set; } = true;
    }
}
