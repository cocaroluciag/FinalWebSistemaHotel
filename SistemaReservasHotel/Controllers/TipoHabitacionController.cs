using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using SistemaReservasHotel.Data;
using SistemaReservasHotel.Models;

namespace SistemaReservasHotel.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class TipoHabitacionController : Controller
    {
        private readonly HotelDbContext _context;

        public TipoHabitacionController(HotelDbContext context)
        {
            _context = context;
        }

        // GET: TipoHabitacion
        public async Task<IActionResult> Index()
        {
            var tiposHabitacion = await _context.TiposHabitacion
                .OrderBy(t => t.Nombre)
                .ToListAsync();

            return View(tiposHabitacion);
        }

        // GET: TipoHabitacion/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var tipoHabitacion = await _context.TiposHabitacion
                .FirstOrDefaultAsync(t => t.Id == id);

            if (tipoHabitacion == null)
                return NotFound();

            return View(tipoHabitacion);
        }

        // GET: TipoHabitacion/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: TipoHabitacion/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TipoHabitacion tipoHabitacion)
        {
            string nombre = tipoHabitacion.Nombre?.Trim() ?? string.Empty;

            if (await _context.TiposHabitacion.AnyAsync(t =>
                t.Nombre.ToLower() == nombre.ToLower()))
            {
                ModelState.AddModelError(
                    nameof(tipoHabitacion.Nombre),
                    "Ya existe un tipo de habitación con ese nombre."
                );
            }

            if (ModelState.IsValid)
            {
                tipoHabitacion.Nombre = nombre;

                _context.TiposHabitacion.Add(tipoHabitacion);

                try
                {
                    await _context.SaveChangesAsync();

                    TempData["Mensaje"] =
                        "El tipo de habitación se creó correctamente.";

                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException)
                {
                    ModelState.AddModelError(
                        nameof(tipoHabitacion.Nombre),
                        "No se pudo guardar el tipo de habitación. Verificá que el nombre no esté repetido."
                    );
                }
            }

            return View(tipoHabitacion);
        }

        // GET: TipoHabitacion/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var tipoHabitacion = await _context.TiposHabitacion
                .FindAsync(id);

            if (tipoHabitacion == null)
                return NotFound();

            return View(tipoHabitacion);
        }

        // POST: TipoHabitacion/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            TipoHabitacion tipoHabitacion)
        {
            if (id != tipoHabitacion.Id)
                return NotFound();

            var tipoExistente = await _context.TiposHabitacion
                .FirstOrDefaultAsync(t => t.Id == id);

            if (tipoExistente == null)
                return NotFound();

            string nombre = tipoHabitacion.Nombre?.Trim() ?? string.Empty;

            if (await _context.TiposHabitacion.AnyAsync(t =>
                t.Id != id &&
                t.Nombre.ToLower() == nombre.ToLower()))
            {
                ModelState.AddModelError(
                    nameof(tipoHabitacion.Nombre),
                    "Ya existe otro tipo de habitación con ese nombre."
                );
            }

            if (ModelState.IsValid)
            {
                tipoExistente.Nombre = nombre;
                tipoExistente.Descripcion = tipoHabitacion.Descripcion;
                tipoExistente.Capacidad = tipoHabitacion.Capacidad;
                tipoExistente.PrecioPorNoche =
                    tipoHabitacion.PrecioPorNoche;

                try
                {
                    await _context.SaveChangesAsync();

                    TempData["Mensaje"] =
                        "El tipo de habitación se actualizó correctamente.";

                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException)
                {
                    ModelState.AddModelError(
                        nameof(tipoHabitacion.Nombre),
                        "No se pudieron guardar los cambios. Verificá que el nombre no esté repetido."
                    );
                }
            }

            return View(tipoHabitacion);
        }

        // GET: TipoHabitacion/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var tipoHabitacion = await _context.TiposHabitacion
                .FirstOrDefaultAsync(t => t.Id == id);

            if (tipoHabitacion == null)
                return NotFound();

            return View(tipoHabitacion);
        }

        // POST: TipoHabitacion/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var tipoHabitacion = await _context.TiposHabitacion
                .FirstOrDefaultAsync(t => t.Id == id);

            if (tipoHabitacion == null)
            {
                TempData["Error"] =
                    "El tipo de habitación no existe.";

                return RedirectToAction(nameof(Index));
            }

            bool tieneHabitaciones = await _context.Habitaciones
                .AnyAsync(h => h.TipoHabitacionId == id);

            if (tieneHabitaciones)
            {
                TempData["Error"] =
                    "No se puede eliminar este tipo de habitación porque tiene habitaciones asociadas.";

                return RedirectToAction(nameof(Index));
            }

            _context.TiposHabitacion.Remove(tipoHabitacion);

            try
            {
                await _context.SaveChangesAsync();

                TempData["Mensaje"] =
                    "El tipo de habitación se eliminó correctamente.";
            }
            catch (DbUpdateException)
            {
                TempData["Error"] =
                    "No se pudo eliminar el tipo de habitación porque tiene datos relacionados.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}