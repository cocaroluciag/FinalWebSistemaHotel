using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using SistemaReservasHotel.Data;
using SistemaReservasHotel.Models;

namespace SistemaReservasHotel.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class EstadoReservaController : Controller
    {
        private readonly HotelDbContext _context;

        public EstadoReservaController(HotelDbContext context)
        {
            _context = context;
        }

        // GET: EstadoReserva
        public async Task<IActionResult> Index()
        {
            var estados = await _context.EstadosReserva
                .OrderBy(e => e.Nombre)
                .ToListAsync();

            return View(estados);
        }

        // GET: EstadoReserva/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var estado = await _context.EstadosReserva
                .FirstOrDefaultAsync(e => e.Id == id);

            if (estado == null)
                return NotFound();

            return View(estado);
        }

        // GET: EstadoReserva/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: EstadoReserva/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EstadoReserva estado)
        {
            string nombre = estado.Nombre?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(nombre))
            {
                ModelState.AddModelError(
                    nameof(estado.Nombre),
                    "El nombre del estado es obligatorio.");
            }
            else if (await _context.EstadosReserva.AnyAsync(e =>
                e.Nombre.ToLower() == nombre.ToLower()))
            {
                ModelState.AddModelError(
                    nameof(estado.Nombre),
                    "Ya existe un estado de reserva con ese nombre.");
            }

            if (ModelState.IsValid)
            {
                estado.Nombre = nombre;

                _context.EstadosReserva.Add(estado);

                try
                {
                    await _context.SaveChangesAsync();

                    TempData["Mensaje"] =
                        "El estado de reserva se creó correctamente.";

                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException)
                {
                    ModelState.AddModelError(
                        nameof(estado.Nombre),
                        "No se pudo guardar el estado. Verificá que el nombre no esté repetido.");
                }
            }

            return View(estado);
        }

        // GET: EstadoReserva/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var estado = await _context.EstadosReserva.FindAsync(id);

            if (estado == null)
                return NotFound();

            // Los estados iniciales conservan sus identificadores y nombres.
            if (id <= 4)
            {
                TempData["Error"] =
                    "Los estados principales del sistema no se pueden modificar.";

                return RedirectToAction(nameof(Index));
            }

            return View(estado);
        }

        // POST: EstadoReserva/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EstadoReserva estado)
        {
            if (id != estado.Id)
                return NotFound();

            var estadoExistente = await _context.EstadosReserva
                .FirstOrDefaultAsync(e => e.Id == id);

            if (estadoExistente == null)
                return NotFound();

            if (id <= 4)
            {
                TempData["Error"] =
                    "Los estados principales del sistema no se pueden modificar.";

                return RedirectToAction(nameof(Index));
            }

            string nombre = estado.Nombre?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(nombre))
            {
                ModelState.AddModelError(
                    nameof(estado.Nombre),
                    "El nombre del estado es obligatorio.");
            }
            else if (await _context.EstadosReserva.AnyAsync(e =>
                e.Id != id &&
                e.Nombre.ToLower() == nombre.ToLower()))
            {
                ModelState.AddModelError(
                    nameof(estado.Nombre),
                    "Ya existe otro estado de reserva con ese nombre.");
            }

            if (ModelState.IsValid)
            {
                estadoExistente.Nombre = nombre;
                estadoExistente.Descripcion = estado.Descripcion;

                try
                {
                    await _context.SaveChangesAsync();

                    TempData["Mensaje"] =
                        "El estado de reserva se actualizó correctamente.";

                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException)
                {
                    ModelState.AddModelError(
                        nameof(estado.Nombre),
                        "No se pudieron guardar los cambios.");
                }
            }

            return View(estado);
        }

        // GET: EstadoReserva/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var estado = await _context.EstadosReserva
                .FirstOrDefaultAsync(e => e.Id == id);

            if (estado == null)
                return NotFound();

            return View(estado);
        }

        // POST: EstadoReserva/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var estado = await _context.EstadosReserva
                .FirstOrDefaultAsync(e => e.Id == id);

            if (estado == null)
            {
                TempData["Error"] =
                    "El estado de reserva no existe.";

                return RedirectToAction(nameof(Index));
            }

            if (id <= 4)
            {
                TempData["Error"] =
                    "Los estados principales del sistema no se pueden eliminar.";

                return RedirectToAction(nameof(Index));
            }

            bool tieneReservas = await _context.Reservas
                .AnyAsync(r => r.EstadoReservaId == id);

            if (tieneReservas)
            {
                TempData["Error"] =
                    "No se puede eliminar este estado porque está asociado a una o más reservas.";

                return RedirectToAction(nameof(Index));
            }

            _context.EstadosReserva.Remove(estado);

            try
            {
                await _context.SaveChangesAsync();

                TempData["Mensaje"] =
                    "El estado de reserva se eliminó correctamente.";
            }
            catch (DbUpdateException)
            {
                TempData["Error"] =
                    "No se pudo eliminar el estado porque tiene datos relacionados.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}