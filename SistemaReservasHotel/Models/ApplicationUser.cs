using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace SistemaReservasHotel.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required]
        [StringLength(80)]
        [Display(Name = "Nombre completo")]
        public string Nombre { get; set; } = string.Empty;
    }
}