using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SistemaReservasHotel.Data;
using SistemaReservasHotel.Models;
using Microsoft.AspNetCore.Authorization;

namespace SistemaReservasHotel.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class PagoController : Controller
    {
        private readonly HotelDbContext _context;

        public PagoController(HotelDbContext context)
        {
            _context = context;
        }

        // GET: Pago
        public async Task<IActionResult> Index()
        {
            var pagos = await _context.Pagos
                .Include(p => p.Reserva)
                .OrderByDescending(p => p.FechaPago)
                .ToListAsync();

            return View(pagos);
        }

        // GET: Pago/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var pago = await _context.Pagos
                .Include(p => p.Reserva)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (pago == null)
                return NotFound();

            return View(pago);
        }

        // GET: Pago/Create
        public IActionResult Create()
        {
            CargarReservas();
            ViewBag.PagoId = null;

            return View();
        }

        // POST: Pago/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Pago pago)
        {
            var reserva = await _context.Reservas
                .FirstOrDefaultAsync(r => r.Id == pago.ReservaId);

            if (reserva == null)
            {
                ModelState.AddModelError(
                    nameof(pago.ReservaId),
                    "La reserva seleccionada no existe.");
            }
            else if (pago.FechaPago.Date > reserva.FechaIngreso.Date)
            {
                ModelState.AddModelError(
                    nameof(pago.FechaPago),
                    "La fecha del pago no puede ser posterior a la fecha de ingreso de la reserva.");
            }

            if (reserva != null && ModelState.IsValid)
            {
                var resumen = await CalcularSaldoAsync(pago.ReservaId);

                if (resumen.SaldoPendiente <= 0)
                {
                    ModelState.AddModelError(
                        nameof(pago.Monto),
                        "Esta reserva no tiene saldo pendiente.");
                }
                else if (pago.Monto > resumen.SaldoPendiente)
                {
                    ModelState.AddModelError(
                        nameof(pago.Monto),
                        $"El importe no puede superar el saldo disponible de {resumen.SaldoPendiente:C}.");
                }
                else
                {
                    _context.Pagos.Add(pago);

                    try
                    {
                        await _context.SaveChangesAsync();

                        TempData["Mensaje"] =
                            "El pago se registró correctamente.";

                        return RedirectToAction(nameof(Index));
                    }
                    catch (DbUpdateException)
                    {
                        ModelState.AddModelError(
                            "",
                            "No se pudo registrar el pago. Verificá los datos e intentá nuevamente.");
                    }
                }
            }

            CargarReservas(pago.ReservaId);
            ViewBag.PagoId = null;

            return View(pago);
        }

        // GET: Pago/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var pago = await _context.Pagos.FindAsync(id);

            if (pago == null)
                return NotFound();

            CargarReservas(pago.ReservaId);
            ViewBag.PagoId = pago.Id;

            return View(pago);
        }

        // POST: Pago/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Pago pago)
        {
            if (id != pago.Id)
                return NotFound();

            var pagoExistente = await _context.Pagos.FindAsync(id);

            if (pagoExistente == null)
                return NotFound();

            // No permitir cambiar el pago a otra reserva.
            if (pago.ReservaId != pagoExistente.ReservaId)
            {
                ModelState.AddModelError(
                    nameof(pago.ReservaId),
                    "No se puede cambiar la reserva asociada a un pago existente.");
            }

            // Utilizar siempre la reserva original.
            pago.ReservaId = pagoExistente.ReservaId;

            var reserva = await _context.Reservas
                .FirstOrDefaultAsync(r =>
                    r.Id == pagoExistente.ReservaId);

            if (reserva == null)
            {
                ModelState.AddModelError(
                    nameof(pago.ReservaId),
                    "La reserva asociada al pago no existe.");
            }
            else if (pago.FechaPago.Date > reserva.FechaIngreso.Date)
            {
                ModelState.AddModelError(
                    nameof(pago.FechaPago),
                    "La fecha del pago no puede ser posterior a la fecha de ingreso de la reserva.");
            }

            // Un pago que ya estaba marcado como Pagado
            // no puede reducir su importe.
            if (pagoExistente.Pagado &&
                pago.Monto < pagoExistente.Monto)
            {
                ModelState.AddModelError(
                    nameof(pago.Monto),
                    "No se puede reducir el importe de un pago que ya está marcado como Pagado.");
            }

            // No permitir volver a marcar como Pendiente
            // un pago que ya fue registrado como Pagado.
            if (pagoExistente.Pagado && !pago.Pagado)
            {
                ModelState.AddModelError(
                    nameof(pago.Pagado),
                    "No se puede cambiar a Pendiente un pago que ya está marcado como Pagado.");
            }

            if (reserva != null && ModelState.IsValid)
            {
                // Se excluye el pago actual para calcular
                // correctamente el saldo disponible.
                var resumen = await CalcularSaldoAsync(
                    pagoExistente.ReservaId,
                    pagoExistente.Id);

                if (resumen.SaldoPendiente <= 0)
                {
                    ModelState.AddModelError(
                        nameof(pago.Monto),
                        "Esta reserva no tiene saldo disponible para modificar el importe.");
                }
                else if (pago.Monto > resumen.SaldoPendiente)
                {
                    ModelState.AddModelError(
                        nameof(pago.Monto),
                        $"El importe no puede superar el saldo disponible de {resumen.SaldoPendiente:C}.");
                }
                else
                {
                    pagoExistente.Monto = pago.Monto;
                    pagoExistente.FechaPago = pago.FechaPago;
                    pagoExistente.MetodoPago = pago.MetodoPago;
                    pagoExistente.Pagado = pago.Pagado;

                    try
                    {
                        await _context.SaveChangesAsync();

                        TempData["Mensaje"] =
                            "El pago se actualizó correctamente.";

                        return RedirectToAction(nameof(Index));
                    }
                    catch (DbUpdateException)
                    {
                        ModelState.AddModelError(
                            "",
                            "No se pudo actualizar el pago. Intentá nuevamente.");
                    }
                }
            }

            CargarReservas(pagoExistente.ReservaId);
            ViewBag.PagoId = pago.Id;

            return View(pago);
        }

        // GET: Pago/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var pago = await _context.Pagos
                .Include(p => p.Reserva)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (pago == null)
                return NotFound();

            return View(pago);
        }

        // POST: Pago/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var pago = await _context.Pagos.FindAsync(id);

            if (pago == null)
            {
                TempData["Error"] =
                    "No se encontró el pago que intenta eliminar.";

                return RedirectToAction(nameof(Index));
            }

            _context.Pagos.Remove(pago);

            try
            {
                await _context.SaveChangesAsync();

                TempData["Mensaje"] =
                    "El pago se eliminó correctamente.";
            }
            catch (DbUpdateException)
            {
                TempData["Error"] =
                    "No se pudo eliminar el pago porque existen datos relacionados.";
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Pago/ObtenerSaldoPendiente
        [HttpGet]
        public async Task<IActionResult> ObtenerSaldoPendiente(
            int reservaId,
            int? pagoId = null)
        {
            var reservaExiste = await _context.Reservas
                .AnyAsync(r => r.Id == reservaId);

            if (!reservaExiste)
                return NotFound();

            var resumen = await CalcularSaldoAsync(reservaId, pagoId);

            return Json(new
            {
                totalReserva = resumen.TotalReserva,
                totalPagado = resumen.TotalPagado,
                totalPendiente = resumen.TotalPendiente,
                saldoPendiente = resumen.SaldoPendiente
            });
        }

        // Calcula alojamiento + servicios - pagos registrados.
        private async Task<(
            decimal TotalReserva,
            decimal TotalPagado,
            decimal TotalPendiente,
            decimal SaldoPendiente)>
            CalcularSaldoAsync(
                int reservaId,
                int? pagoIdExcluir = null)
        {
            decimal precioAlojamiento = await _context.Reservas
                .Where(r => r.Id == reservaId)
                .Select(r => (decimal?)r.PrecioTotal)
                .FirstOrDefaultAsync() ?? 0m;

            // Se tiene en cuenta el precio aplicado
            // multiplicado por la cantidad contratada.
            decimal totalServicios = await _context.ReservasServicios
                .Where(rs => rs.ReservaId == reservaId)
                .SumAsync(rs =>
                    (decimal?)(rs.PrecioAplicado * rs.Cantidad)) ?? 0m;

            var consultaPagos = _context.Pagos
                .Where(p => p.ReservaId == reservaId);

            if (pagoIdExcluir.HasValue)
            {
                consultaPagos = consultaPagos
                    .Where(p => p.Id != pagoIdExcluir.Value);
            }

            // Total de pagos marcados como Pagados.
            decimal totalPagado = await consultaPagos
                .Where(p => p.Pagado)
                .SumAsync(p => (decimal?)p.Monto) ?? 0m;

            // Total de pagos que todavía están Pendientes.
            decimal totalPendiente = await consultaPagos
                .Where(p => !p.Pagado)
                .SumAsync(p => (decimal?)p.Monto) ?? 0m;

            decimal totalReserva =
                precioAlojamiento + totalServicios;

            // Tanto los pagos realizados como los pendientes
            // reservan parte del saldo de la reserva.
            decimal saldoPendiente = Math.Max(
                0m,
                totalReserva - totalPagado - totalPendiente);

            return (
                totalReserva,
                totalPagado,
                totalPendiente,
                saldoPendiente);
        }

        // Cargar reservas en el dropdown.
        private void CargarReservas(int? seleccionado = null)
        {
            ViewBag.ReservaId = new SelectList(
                _context.Reservas
                    .OrderBy(r => r.Id)
                    .ToList(),
                "Id",
                "Id",
                seleccionado);
        }
    }
}