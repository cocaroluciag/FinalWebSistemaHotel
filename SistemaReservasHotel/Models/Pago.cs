using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaReservasHotel.Models
{
    public class Pago
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Reserva")]
        public int ReservaId { get; set; }

        public Reserva? Reserva { get; set; }

        [Required]
        [Column(TypeName = "decimal(12,2)")]
        [Range(1, 1000000000)]
        public decimal Monto { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha de pago")]
        public DateTime FechaPago { get; set; } = DateTime.Today;

        [Required]
        [StringLength(40)]
        [Display(Name = "Método de pago")]
        public string MetodoPago { get; set; } = string.Empty;

        [Display(Name = "Pagado")]
        public bool Pagado { get; set; }
    }
}