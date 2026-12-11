using System.ComponentModel.DataAnnotations;

namespace SistemaReservasHotel.Models
{
    public class EstadoReserva
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del estado es obligatorio")]
        [StringLength(40)]
        [Display(Name = "Estado")]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(150)]
        public string? Descripcion { get; set; }
    }
}