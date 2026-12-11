using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaReservasHotel.Models
{
    public class Habitacion
    {
        public int Id { get; set; }

        [Required]
        [StringLength(10)]
        [Display(Name = "Número de habitación")]
        public string Numero { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Tipo de habitación")]
        public int TipoHabitacionId { get; set; }

        [ForeignKey("TipoHabitacionId")]
        public TipoHabitacion? TipoHabitacion { get; set; }

        [Required]
        [Display(Name = "Disponible")]
        public bool Disponible { get; set; } = true;

        [StringLength(250)]
        public string? Observaciones { get; set; }
    }
}