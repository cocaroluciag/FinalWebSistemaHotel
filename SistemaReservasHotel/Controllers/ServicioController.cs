using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using SistemaReservasHotel.Data;
using SistemaReservasHotel.Models;

namespace SistemaReservasHotel.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class ServicioController : Controller
    {
        private readonly HotelDbContext _context;

        public ServicioController(HotelDbContext context)
        {
            _context = context;
        }

        // GET: Servicio
        public async Task<IActionResult> Index()
        {
            var servicios = await _context.Servicios
                .OrderBy(s => s.Nombre)
                .ToListAsync();

            return View(servicios);
        }

        // GET: Servicio/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var servicio = await _context.Servicios
                .FirstOrDefaultAsync(s => s.Id == id);

            if (servicio == null)
                return NotFound();

            return View(servicio);
        }

        // GET: Servicio/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Servicio/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Servicio servicio)
        {
            string nombre = servicio.Nombre?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(nombre))
            {
                ModelState.AddModelError(
                    nameof(servicio.Nombre),
                    "El nombre del servicio es obligatorio."
                );
            }
            else if (await _context.Servicios.AnyAsync(s =>
                s.Nombre.ToLower() == nombre.ToLower()))
            {
                ModelState.AddModelError(
                    nameof(servicio.Nombre),
                    "Ya existe un servicio con ese nombre."
                );
            }

            if (ModelState.IsValid)
            {
                servicio.Nombre = nombre;

                _context.Servicios.Add(servicio);

                try
                {
                    await _context.SaveChangesAsync();

                    TempData["Mensaje"] =
                        "El servicio se creó correctamente.";

                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException)
                {
                    ModelState.AddModelError(
                        nameof(servicio.Nombre),
                        "No se pudo guardar el servicio. Verificá que el nombre no esté repetido."
                    );
                }
            }

            return View(servicio);
        }

        // GET: Servicio/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var servicio = await _context.Servicios.FindAsync(id);

            if (servicio == null)
                return NotFound();

            return View(servicio);
        }

        // POST: Servicio/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Servicio servicio)
        {
            if (id != servicio.Id)
                return NotFound();

            var servicioExistente = await _context.Servicios
                .FirstOrDefaultAsync(s => s.Id == id);

            if (servicioExistente == null)
                return NotFound();

            string nombre = servicio.Nombre?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(nombre))
            {
                ModelState.AddModelError(
                    nameof(servicio.Nombre),
                    "El nombre del servicio es obligatorio."
                );
            }
            else if (await _context.Servicios.AnyAsync(s =>
                s.Id != id &&
                s.Nombre.ToLower() == nombre.ToLower()))
            {
                ModelState.AddModelError(
                    nameof(servicio.Nombre),
                    "Ya existe otro servicio con ese nombre."
                );
            }

            if (ModelState.IsValid)
            {
                servicioExistente.Nombre = nombre;
                servicioExistente.Descripcion = servicio.Descripcion;
                servicioExistente.Precio = servicio.Precio;
                servicioExistente.Disponible = servicio.Disponible;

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
                        nameof(servicio.Nombre),
                        "No se pudieron guardar los cambios."
                    );
                }
            }

            return View(servicio);
        }

        // GET: Servicio/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var servicio = await _context.Servicios
                .FirstOrDefaultAsync(s => s.Id == id);

            if (servicio == null)
                return NotFound();

            return View(servicio);
        }

        // POST: Servicio/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var servicio = await _context.Servicios
                .FirstOrDefaultAsync(s => s.Id == id);

            if (servicio == null)
            {
                TempData["Error"] = "El servicio no existe.";
                return RedirectToAction(nameof(Index));
            }

            bool tieneReservas = await _context.ReservasServicios
                .AnyAsync(rs => rs.ServicioId == id);

            if (tieneReservas)
            {
                TempData["Error"] =
                    "No se puede eliminar este servicio porque está asociado a una o más reservas.";

                return RedirectToAction(nameof(Index));
            }

            _context.Servicios.Remove(servicio);

            try
            {
                await _context.SaveChangesAsync();

                TempData["Mensaje"] =
                    "El servicio se eliminó correctamente.";
            }
            catch (DbUpdateException)
            {
                TempData["Error"] =
                    "No se pudo eliminar el servicio porque tiene datos relacionados.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}