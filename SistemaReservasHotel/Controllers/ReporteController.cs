using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaReservasHotel.Data;

namespace SistemaReservasHotel.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class ReporteController : Controller
    {
        private readonly HotelDbContext _context;

        public ReporteController(HotelDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Reservas()
        {
            var reservas = await _context.ReservasReporte
                .FromSqlRaw("EXEC sp_ObtenerReservas")
                .ToListAsync();

            return View(reservas);
        }
    }
}