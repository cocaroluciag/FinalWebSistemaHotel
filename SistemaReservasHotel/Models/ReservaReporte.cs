using System.ComponentModel.DataAnnotations;

namespace SistemaReservasHotel.Models
{
    public class ReservaReporte
    {
        public int Id { get; set; }

        [Display(Name = "Fecha de ingreso")]
        public DateTime FechaIngreso { get; set; }

        [Display(Name = "Fecha de salida")]
        public DateTime FechaSalida { get; set; }

        [Display(Name = "Cantidad de huéspedes")]
        public int CantidadHuespedes { get; set; }

        [Display(Name = "Precio total")]
        public decimal PrecioTotal { get; set; }

        public string? Observaciones { get; set; }

        [Display(Name = "Habitación")]
        public string NumeroHabitacion { get; set; } = string.Empty;

        [Display(Name = "Estado")]
        public string EstadoReserva { get; set; } = string.Empty;

        [Display(Name = "Correo del cliente")]
        public string EmailUsuario { get; set; } = string.Empty;
    }
}