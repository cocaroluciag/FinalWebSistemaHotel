using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace SistemaReservasHotel.ViewModels
{
    public class ReservaCreateViewModel
    {
        [Required(ErrorMessage = "La fecha de ingreso es obligatoria.")]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha de ingreso")]
        public DateTime FechaIngreso { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "La fecha de salida es obligatoria.")]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha de salida")]
        public DateTime FechaSalida { get; set; } = DateTime.Today.AddDays(1);

        [Required(ErrorMessage = "La cantidad de huéspedes es obligatoria.")]
        [Range(1, 20, ErrorMessage = "La cantidad de huéspedes debe estar entre 1 y 20.")]
        [Display(Name = "Cantidad de huéspedes")]
        public int CantidadHuespedes { get; set; } = 1;

        [Required(ErrorMessage = "Debés seleccionar un tipo de habitación.")]
        [Range(1, int.MaxValue, ErrorMessage = "Seleccioná un tipo de habitación válido.")]
        [Display(Name = "Tipo de habitación")]
        public int TipoHabitacionId { get; set; }

        [Required(ErrorMessage = "Debés seleccionar una habitación.")]
        [Range(1, int.MaxValue, ErrorMessage = "Seleccioná una habitación válida.")]
        [Display(Name = "Habitación")]
        public int HabitacionId { get; set; }

        [StringLength(500, ErrorMessage = "Las observaciones no pueden superar los 500 caracteres.")]
        [Display(Name = "Observaciones")]
        public string? Observaciones { get; set; }

        [Display(Name = "Cliente")]
        public string? UsuarioId { get; set; }

        public IEnumerable<SelectListItem> TiposHabitacion { get; set; }
            = new List<SelectListItem>();

        public IEnumerable<SelectListItem> Habitaciones { get; set; }
            = new List<SelectListItem>();

        public IEnumerable<SelectListItem> Clientes { get; set; }
            = new List<SelectListItem>();
    }
}