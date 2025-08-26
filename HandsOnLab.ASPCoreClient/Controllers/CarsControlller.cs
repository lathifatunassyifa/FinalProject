using Microsoft.AspNetCore.Mvc;
using HandsOnLab.ASPCoreClient.Models;

namespace HandsOnLab.ASPCoreClient.Controllers
{
    public class CarsController : Controller
    {
        private readonly ICarService _svc;
        public CarsController(ICarService svc) => _svc = svc;

        // GET /Cars
        public async Task<IActionResult> Index(string? q = null)
        {
            var data = await _svc.GetAllAsync();
            if (!string.IsNullOrWhiteSpace(q))
            {
                var t = q.Trim().ToLowerInvariant();
                data = data.Where(x => x.Model.ToLower().Contains(t)
                                     || x.Color.ToLower().Contains(t)
                                     || x.Year.ToString().Contains(t)).ToList();
            }
            return View(data);
        }

        // GET /Cars/Create
        public IActionResult Create() => View(new CarInsert());

        // POST /Cars/Create
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CarInsert body)
        {
            if (!ModelState.IsValid) return View(body);
            var created = await _svc.CreateAsync(body);
            TempData["msg"] = $"Car #{created.CarId} created.";
            return RedirectToAction(nameof(Index));
        }

        // GET /Cars/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var car = await _svc.GetByIdAsync(id);
            if (car is null) return NotFound();
            var vm = new CarInsert { Model = car.Model, Year = car.Year, Color = car.Color };
            ViewBag.CarId = car.CarId;
            return View(vm);
        }

        // POST /Cars/Edit/5
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CarInsert body)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.CarId = id;
                return View(body);
            }
            var updated = await _svc.UpdateAsync(id, body);
            TempData["msg"] = $"Car #{updated.CarId} updated.";
            return RedirectToAction(nameof(Index));
        }

        // GET /Cars/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var car = await _svc.GetByIdAsync(id);
            return car is null ? NotFound() : View(car);
        }

        // POST /Cars/Delete/5
        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var ok = await _svc.DeleteAsync(id);
            TempData["msg"] = ok ? $"Car #{id} deleted." : $"Failed to delete car #{id}.";
            return RedirectToAction(nameof(Index));
        }
    }
}
