using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaReservasHotel.Models
{
    public class Reserva
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Fecha de ingreso")]
        [DataType(DataType.Date)]
        public DateTime FechaIngreso { get; set; }

        [Required]
        [Display(Name = "Fecha de salida")]
        [DataType(DataType.Date)]
        public DateTime FechaSalida { get; set; }

        [Required]
        [Range(1, 10, ErrorMessage = "La cantidad de huéspedes debe estar entre 1 y 10")]
        [Display(Name = "Cantidad de huéspedes")]
        public int CantidadHuespedes { get; set; }

        [Required]
        [Display(Name = "Habitación")]
        public int HabitacionId { get; set; }

        public Habitacion? Habitacion { get; set; }

        [Required]
        [Display(Name = "Estado de reserva")]
        public int EstadoReservaId { get; set; }

        public EstadoReserva? EstadoReserva { get; set; }

        [Required]
        [Display(Name = "Usuario")]
        public string UsuarioId { get; set; } = string.Empty;

        public ApplicationUser? Usuario { get; set; }

        [Column(TypeName = "decimal(12,2)")]
        [Range(0, 1000000000)]
        [Display(Name = "Precio total")]
        public decimal PrecioTotal { get; set; }

        [StringLength(500)]
        public string? Observaciones { get; set; }
    }
}