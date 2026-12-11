using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SistemaReservasHotel.Data;
using SistemaReservasHotel.Models;
using SistemaReservasHotel.Services;

namespace SistemaReservasHotel.Controllers
{
    [Authorize]
    public class ReservaServicioController : Controller
    {
        private readonly HotelDbContext _context;
        private readonly IReservaService _reservaService;

        public ReservaServicioController(
            HotelDbContext context,
            IReservaService reservaService)
        {
            _context = context;
            _reservaService = reservaService;
        }

        // GET: ReservaServicio
        public async Task<IActionResult> Index()
        {
            if (!EsAdministrador() && !EsCliente())
                return Forbid();

            var consulta = _context.ReservasServicios
                .Include(rs => rs.Reserva)
                .Include(rs => rs.Servicio)
                .AsQueryable();

            if (EsCliente())
            {
                var usuarioId = ObtenerUsuarioId();

                if (string.IsNullOrEmpty(usuarioId))
                    return Forbid();

                consulta = consulta.Where(
                    rs => rs.Reserva!.UsuarioId == usuarioId);
            }

            var reservasServicios = await consulta
                .OrderByDescending(rs => rs.Id)
                .ToListAsync();

            return View(reservasServicios);
        }

        // GET: ReservaServicio/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            if (!EsAdministrador() && !EsCliente())
                return Forbid();

            var reservaServicio = await _context.ReservasServicios
                .Include(rs => rs.Reserva)
                .Include(rs => rs.Servicio)
                .FirstOrDefaultAsync(rs => rs.Id == id);

            if (reservaServicio == null)
                return NotFound();

            if (EsCliente())
            {
                var usuarioId = ObtenerUsuarioId();

                if (string.IsNullOrEmpty(usuarioId) ||
                    reservaServicio.Reserva?.UsuarioId != usuarioId)
                {
                    return Forbid();
                }
            }

            return View(reservaServicio);
        }

        // GET: ReservaServicio/Create
        public async Task<IActionResult> Create()
        {
            if (!EsAdministrador() && !EsCliente())
                return Forbid();

            await CargarListas();

            return View();
        }

        // POST: ReservaServicio/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            ReservaServicio reservaServicio)
        {
            if (!EsAdministrador() && !EsCliente())
                return Forbid();

            ModelState.Remove(nameof(reservaServicio.PrecioAplicado));
            ModelState.Remove(nameof(reservaServicio.Reserva));
            ModelState.Remove(nameof(reservaServicio.Servicio));

            if (!ModelState.IsValid)
            {
                await CargarListas(
                    reservaServicio.ReservaId,
                    reservaServicio.ServicioId);

                return View(reservaServicio);
            }

            var reserva = await _context.Reservas
                .FirstOrDefaultAsync(r =>
                    r.Id == reservaServicio.ReservaId);

            if (reserva == null)
            {
                ModelState.AddModelError(
                    nameof(reservaServicio.ReservaId),
                    "La reserva seleccionada no existe.");

                await CargarListas(
                    reservaServicio.ReservaId,
                    reservaServicio.ServicioId);

                return View(reservaServicio);
            }

            if (!PermiteContratarServicios(reserva.EstadoReservaId))
            {
                ModelState.AddModelError(
                    nameof(reservaServicio.ReservaId),
                    "No se pueden contratar servicios para una reserva cancelada o finalizada.");

                await CargarListas(
                    reservaServicio.ReservaId,
                    reservaServicio.ServicioId);

                return View(reservaServicio);
            }

            if (EsCliente())
            {
                var usuarioId = ObtenerUsuarioId();

                if (string.IsNullOrEmpty(usuarioId) ||
                    reserva.UsuarioId != usuarioId)
                {
                    return Forbid();
                }
            }

            var servicio = await _context.Servicios
                .FirstOrDefaultAsync(s =>
                    s.Id == reservaServicio.ServicioId &&
                    s.Disponible);

            if (servicio == null)
            {
                ModelState.AddModelError(
                    nameof(reservaServicio.ServicioId),
                    "El servicio seleccionado no existe o no está disponible.");

                await CargarListas(
                    reservaServicio.ReservaId,
                    reservaServicio.ServicioId);

                return View(reservaServicio);
            }

            reservaServicio.PrecioAplicado =
                _reservaService.CalcularTotalServicios(
                    servicio.Precio,
                    reservaServicio.Cantidad);

            _context.ReservasServicios.Add(reservaServicio);

            try
            {
                await _context.SaveChangesAsync();

                TempData["Mensaje"] =
                    "El servicio se agregó a la reserva correctamente.";

                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "No se pudo agregar el servicio. Intentá nuevamente.");

                await CargarListas(
                    reservaServicio.ReservaId,
                    reservaServicio.ServicioId);

                return View(reservaServicio);
            }
        }

        // GET: ReservaServicio/Edit/5
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var reservaServicio = await _context.ReservasServicios
                .Include(rs => rs.Reserva)
                .FirstOrDefaultAsync(rs => rs.Id == id);

            if (reservaServicio == null)
                return NotFound();

            if (reservaServicio.Reserva == null ||
                !PermiteContratarServicios(
                    reservaServicio.Reserva.EstadoReservaId))
            {
                TempData["Error"] =
                    "No se pueden modificar servicios asociados a reservas canceladas o finalizadas.";

                return RedirectToAction(nameof(Index));
            }

            await CargarListas(
                reservaServicio.ReservaId,
                reservaServicio.ServicioId,
                reservaServicio.Id);

            return View(reservaServicio);
        }

        // POST: ReservaServicio/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Edit(
            int id,
            ReservaServicio reservaServicio)
        {
            if (id != reservaServicio.Id)
                return NotFound();

            ModelState.Remove(nameof(reservaServicio.PrecioAplicado));
            ModelState.Remove(nameof(reservaServicio.Reserva));
            ModelState.Remove(nameof(reservaServicio.Servicio));

            var existente = await _context.ReservasServicios
                .Include(rs => rs.Reserva)
                .FirstOrDefaultAsync(rs => rs.Id == id);

            if (existente == null)
                return NotFound();

            if (existente.Reserva == null ||
                !PermiteContratarServicios(
                    existente.Reserva.EstadoReservaId))
            {
                TempData["Error"] =
                    "No se pueden modificar servicios asociados a reservas canceladas o finalizadas.";

                return RedirectToAction(nameof(Index));
            }

            if (!ModelState.IsValid)
            {
                await CargarListas(
                    reservaServicio.ReservaId,
                    reservaServicio.ServicioId,
                    id);

                return View(reservaServicio);
            }

            var reserva = await _context.Reservas
                .FirstOrDefaultAsync(r =>
                    r.Id == reservaServicio.ReservaId);

            if (reserva == null)
            {
                ModelState.AddModelError(
                    nameof(reservaServicio.ReservaId),
                    "La reserva seleccionada no existe.");
            }
            else if (!PermiteContratarServicios(reserva.EstadoReservaId))
            {
                ModelState.AddModelError(
                    nameof(reservaServicio.ReservaId),
                    "Solo se pueden asociar servicios a reservas pendientes o confirmadas.");
            }

            var servicio = await _context.Servicios
                .FirstOrDefaultAsync(s =>
                    s.Id == reservaServicio.ServicioId);

            if (servicio == null)
            {
                ModelState.AddModelError(
                    nameof(reservaServicio.ServicioId),
                    "El servicio seleccionado no existe.");
            }
            else if (!servicio.Disponible &&
                     servicio.Id != existente.ServicioId)
            {
                ModelState.AddModelError(
                    nameof(reservaServicio.ServicioId),
                    "No se puede seleccionar un servicio que no está disponible.");
            }

            if (!ModelState.IsValid)
            {
                await CargarListas(
                    reservaServicio.ReservaId,
                    reservaServicio.ServicioId,
                    id);

                return View(reservaServicio);
            }

            bool mantieneMismoServicio =
                servicio!.Id == existente.ServicioId;

            decimal precioUnitario;

            if (mantieneMismoServicio)
            {
                precioUnitario = existente.Cantidad > 0
                    ? existente.PrecioAplicado / existente.Cantidad
                    : servicio.Precio;
            }
            else
            {
                precioUnitario = servicio.Precio;
            }

            existente.ReservaId = reservaServicio.ReservaId;
            existente.ServicioId = reservaServicio.ServicioId;
            existente.Cantidad = reservaServicio.Cantidad;

            existente.PrecioAplicado =
                _reservaService.CalcularTotalServicios(
                    precioUnitario,
                    existente.Cantidad);

            try
            {
                await _context.SaveChangesAsync();

                TempData["Mensaje"] =
                    "El servicio se actualizó correctamente.";

                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "No se pudieron guardar los cambios. Intentá nuevamente.");

                await CargarListas(
                    reservaServicio.ReservaId,
                    reservaServicio.ServicioId,
                    id);

                return View(reservaServicio);
            }
        }

        // GET: ReservaServicio/Delete/5
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var reservaServicio = await _context.ReservasServicios
                .Include(rs => rs.Reserva)
                .Include(rs => rs.Servicio)
                .FirstOrDefaultAsync(rs => rs.Id == id);

            if (reservaServicio == null)
                return NotFound();

            if (reservaServicio.Reserva == null ||
                !PermiteContratarServicios(
                    reservaServicio.Reserva.EstadoReservaId))
            {
                TempData["Error"] =
                    "No se pueden eliminar servicios del historial de reservas canceladas o finalizadas.";

                return RedirectToAction(nameof(Index));
            }

            return View(reservaServicio);
        }

        // POST: ReservaServicio/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var reservaServicio = await _context.ReservasServicios
                .Include(rs => rs.Reserva)
                .FirstOrDefaultAsync(rs => rs.Id == id);

            if (reservaServicio == null)
            {
                TempData["Error"] =
                    "No se encontró el servicio que se desea eliminar.";

                return RedirectToAction(nameof(Index));
            }

            if (reservaServicio.Reserva == null ||
                !PermiteContratarServicios(
                    reservaServicio.Reserva.EstadoReservaId))
            {
                TempData["Error"] =
                    "No se pueden eliminar servicios del historial de reservas canceladas o finalizadas.";

                return RedirectToAction(nameof(Index));
            }

            _context.ReservasServicios.Remove(reservaServicio);

            try
            {
                await _context.SaveChangesAsync();

                TempData["Mensaje"] =
                    "El servicio se eliminó correctamente.";
            }
            catch (DbUpdateException)
            {
                TempData["Error"] =
                    "No se pudo eliminar el servicio. Intentá nuevamente.";
            }

            return RedirectToAction(nameof(Index));
        }

        // Carga únicamente reservas pendientes o confirmadas.
        private async Task CargarListas(
            int? reservaSeleccionada = null,
            int? servicioSeleccionado = null,
            int? reservaServicioId = null)
        {
            var reservas = _context.Reservas
                .AsNoTracking()
                .Where(r =>
                    r.EstadoReservaId == 1 ||
                    r.EstadoReservaId == 2)
                .AsQueryable();

            if (EsCliente())
            {
                var usuarioId = ObtenerUsuarioId();

                reservas = reservas.Where(
                    r => r.UsuarioId == usuarioId);
            }

            var listaReservas = await reservas
                .OrderBy(r => r.Id)
                .ToListAsync();

            ViewBag.ReservaId = new SelectList(
                listaReservas,
                "Id",
                "Id",
                reservaSeleccionada);

            var servicios = await _context.Servicios
                .AsNoTracking()
                .Where(s =>
                    s.Disponible ||
                    (reservaServicioId.HasValue &&
                     s.Id == servicioSeleccionado))
                .OrderBy(s => s.Nombre)
                .ToListAsync();

            ViewBag.ServicioId = new SelectList(
                servicios,
                "Id",
                "Nombre",
                servicioSeleccionado);

            ViewBag.PreciosServicios = servicios.ToDictionary(
                s => s.Id,
                s => s.Precio);
        }

        private bool PermiteContratarServicios(int estadoReservaId)
        {
            return estadoReservaId == 1 ||
                   estadoReservaId == 2;
        }

        private bool EsAdministrador()
        {
            return User.IsInRole("Administrador");
        }

        private bool EsCliente()
        {
            return User.IsInRole("Cliente");
        }

        private string? ObtenerUsuarioId()
        {
            return User.FindFirstValue(
                ClaimTypes.NameIdentifier);
        }
    }
}