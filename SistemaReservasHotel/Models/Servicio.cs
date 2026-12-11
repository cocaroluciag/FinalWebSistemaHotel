using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaReservasHotel.Models
{
    public class Servicio
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del servicio es obligatorio")]
        [StringLength(80)]
        [Display(Name = "Nombre del servicio")]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(250)]
        public string? Descripcion { get; set; }

        [Required]
        [Column(TypeName = "decimal(12,2)")]
        [Range(0, 10000000)]
        public decimal Precio { get; set; }

        [Display(Name = "Disponible")]
        public bool Disponible { get; set; } = true;
    }
}