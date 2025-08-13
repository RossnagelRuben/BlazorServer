using System.ComponentModel.DataAnnotations;

namespace TIENDA.Models
{
    public class Presentacion
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        public int Fracciones { get; set; } = 1;

        [StringLength(50)]
        public string TipoMedida { get; set; } = "Unidades";

        [Required(ErrorMessage = "El tipo de presentación es obligatorio")]
        [StringLength(20)]
        public string Tipo { get; set; } = "Unidad"; // "Bulto" o "Unidad"

        public string Color { get; set; } = "#007bff"; // Azul para Unidad, Amarillo para Bulto

        public bool Activo { get; set; } = true;
    }
}
