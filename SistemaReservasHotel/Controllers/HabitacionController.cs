using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using SistemaReservasHotel.Data;
using SistemaReservasHotel.Models;

namespace SistemaReservasHotel.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class HabitacionController : Controller
    {
        private readonly HotelDbContext _context;

        public HabitacionController(HotelDbContext context)
        {
            _context = context;
        }

        // GET: Habitacion
        public async Task<IActionResult> Index()
        {
            var habitaciones = await _context.Habitaciones
                .Include(h => h.TipoHabitacion)
                .OrderBy(h => h.Numero)
                .ToListAsync();

            return View(habitaciones);
        }

        // GET: Habitacion/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var habitacion = await _context.Habitaciones
                .Include(h => h.TipoHabitacion)
                .FirstOrDefaultAsync(h => h.Id == id);

            if (habitacion == null)
                return NotFound();

            return View(habitacion);
        }

        // GET: Habitacion/Create
        public IActionResult Create()
        {
            CargarTiposHabitacion();
            return View();
        }

        // POST: Habitacion/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Habitacion habitacion)
        {
            if (await _context.Habitaciones.AnyAsync(h =>
                h.Numero.ToLower() == habitacion.Numero.Trim().ToLower()))
            {
                ModelState.AddModelError(
                    nameof(habitacion.Numero),
                    "Ya existe una habitación con ese número."
                );
            }

            if (!await _context.TiposHabitacion.AnyAsync(t =>
                t.Id == habitacion.TipoHabitacionId))
            {
                ModelState.AddModelError(
                    nameof(habitacion.TipoHabitacionId),
                    "Seleccioná un tipo de habitación válido."
                );
            }

            if (ModelState.IsValid)
            {
                habitacion.Numero = habitacion.Numero.Trim();

                _context.Habitaciones.Add(habitacion);

                try
                {
                    await _context.SaveChangesAsync();

                    TempData["Mensaje"] = "La habitación se creó correctamente.";

                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException)
                {
                    ModelState.AddModelError(
                        nameof(habitacion.Numero),
                        "No se pudo guardar la habitación. Verificá que el número no esté repetido."
                    );
                }
            }

            CargarTiposHabitacion(habitacion.TipoHabitacionId);

            return View(habitacion);
        }

        // GET: Habitacion/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var habitacion = await _context.Habitaciones.FindAsync(id);

            if (habitacion == null)
                return NotFound();

            CargarTiposHabitacion(habitacion.TipoHabitacionId);

            return View(habitacion);
        }

        // POST: Habitacion/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Habitacion habitacion)
        {
            if (id != habitacion.Id)
                return NotFound();

            var habitacionExistente = await _context.Habitaciones
                .FirstOrDefaultAsync(h => h.Id == id);

            if (habitacionExistente == null)
                return NotFound();

            if (await _context.Habitaciones.AnyAsync(h =>
                h.Id != id &&
                h.Numero.ToLower() == habitacion.Numero.Trim().ToLower()))
            {
                ModelState.AddModelError(
                    nameof(habitacion.Numero),
                    "Ya existe otra habitación con ese número."
                );
            }

            if (!await _context.TiposHabitacion.AnyAsync(t =>
                t.Id == habitacion.TipoHabitacionId))
            {
                ModelState.AddModelError(
                    nameof(habitacion.TipoHabitacionId),
                    "Seleccioná un tipo de habitación válido."
                );
            }

            if (ModelState.IsValid)
            {
                habitacionExistente.Numero = habitacion.Numero.Trim();
                habitacionExistente.TipoHabitacionId = habitacion.TipoHabitacionId;
                habitacionExistente.Disponible = habitacion.Disponible;
                habitacionExistente.Observaciones = habitacion.Observaciones;

                try
                {
                    await _context.SaveChangesAsync();

                    TempData["Mensaje"] = "La habitación se actualizó correctamente.";

                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException)
                {
                    ModelState.AddModelError(
                        nameof(habitacion.Numero),
                        "No se pudieron guardar los cambios. Verificá que el número no esté repetido."
                    );
                }
            }

            CargarTiposHabitacion(habitacion.TipoHabitacionId);

            return View(habitacion);
        }

        // GET: Habitacion/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var habitacion = await _context.Habitaciones
                .Include(h => h.TipoHabitacion)
                .FirstOrDefaultAsync(h => h.Id == id);

            if (habitacion == null)
                return NotFound();

            return View(habitacion);
        }

        // POST: Habitacion/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var habitacion = await _context.Habitaciones
                .FirstOrDefaultAsync(h => h.Id == id);

            if (habitacion == null)
            {
                TempData["Error"] = "La habitación no existe.";
                return RedirectToAction(nameof(Index));
            }

            bool tieneReservas = await _context.Reservas
                .AnyAsync(r => r.HabitacionId == id);

            if (tieneReservas)
            {
                TempData["Error"] =
                    "No se puede eliminar la habitación porque tiene reservas asociadas.";

                return RedirectToAction(nameof(Index));
            }

            _context.Habitaciones.Remove(habitacion);

            try
            {
                await _context.SaveChangesAsync();

                TempData["Mensaje"] = "La habitación se eliminó correctamente.";
            }
            catch (DbUpdateException)
            {
                TempData["Error"] =
                    "No se pudo eliminar la habitación porque tiene datos relacionados.";
            }

            return RedirectToAction(nameof(Index));
        }

        // Cargar tipos de habitación en el dropdown
        private void CargarTiposHabitacion(int? seleccionado = null)
        {
            ViewBag.TipoHabitacionId = new SelectList(
                _context.TiposHabitacion
                    .OrderBy(t => t.Nombre)
                    .ToList(),
                "Id",
                "Nombre",
                seleccionado
            );
        }
    }
}