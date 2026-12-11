using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaReservasHotel.Models
{
    public class ReservaServicio
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Reserva")]
        public int ReservaId { get; set; }

        public Reserva? Reserva { get; set; }

        [Required]
        [Display(Name = "Servicio")]
        public int ServicioId { get; set; }

        public Servicio? Servicio { get; set; }

        [Required]
        [Range(1, 100)]
        public int Cantidad { get; set; } = 1;

        [Required]
        [Column(TypeName = "decimal(12,2)")]
        [Range(0, 10000000)]
        [Display(Name = "Precio aplicado")]
        public decimal PrecioAplicado { get; set; }
    }
}