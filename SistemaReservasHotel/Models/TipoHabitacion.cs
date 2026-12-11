using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaReservasHotel.Models
{
    public class TipoHabitacion
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(60)]
        [Display(Name = "Tipo de habitación")]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(250)]
        [Display(Name = "Descripción")]
        public string? Descripcion { get; set; }

        [Required(ErrorMessage = "La capacidad es obligatoria")]
        [Range(1, 10, ErrorMessage = "La capacidad debe estar entre 1 y 10 personas")]
        public int Capacidad { get; set; }

        [Required(ErrorMessage = "El precio es obligatorio")]
        [Range(1, 10000000, ErrorMessage = "Ingresá un precio válido")]
        [Display(Name = "Precio por noche")]
        [Column(TypeName = "decimal(12,2)")]
        public decimal PrecioPorNoche { get; set; }

        public ICollection<Habitacion> Habitaciones { get; set; } = new List<Habitacion>();
    }
}