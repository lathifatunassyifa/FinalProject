using Microsoft.AspNetCore.Mvc;
using HandsOnLab.ASPCoreClient.Models;

namespace HandsOnLab.ASPCoreClient.Controllers
{
    public class GuestsController : Controller
    {
        private readonly IGuestService _svc;
        public GuestsController(IGuestService svc) => _svc = svc;

        // GET /Guests
        public async Task<IActionResult> Index(string? q = null)
        {
            var data = await _svc.GetAllAsync();
            if (!string.IsNullOrWhiteSpace(q))
            {
                var t = q.Trim().ToLowerInvariant();
                data = data.Where(g =>
                    g.FullName.ToLower().Contains(t) ||
                    (g.Email ?? "").ToLower().Contains(t) ||
                    (g.Phone ?? "").ToLower().Contains(t)).ToList();
            }
            return View(data);
        }

        // GET /Guests/Create
        public IActionResult Create() => View(new GuestInsert());

        // POST /Guests/Create
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(GuestInsert body)
        {
            if (!ModelState.IsValid) return View(body);
            
            try
            {
                var created = await _svc.CreateAsync(body);
                TempData["msg"] = $"Guest #{created.GuestId} created.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error creating guest: {ex.Message}");
                return View(body);
            }
        }

        // GET /Guests/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var guest = await _svc.GetByIdAsync(id);
            return guest is null ? NotFound() : View(guest);
        }

        // POST /Guests/Edit/5
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Guest body)
        {
            if (id != body.GuestId) return BadRequest();
            if (!ModelState.IsValid) return View(body);

            var updated = await _svc.UpdateAsync(id, body);
            TempData["msg"] = $"Guest #{updated.GuestId} updated.";
            return RedirectToAction(nameof(Index));
        }

        // GET /Guests/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var guest = await _svc.GetByIdAsync(id);
            return guest is null ? NotFound() : View(guest);
        }

        // POST /Guests/Delete/5
        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var ok = await _svc.DeleteAsync(id);
            TempData["msg"] = ok ? $"Guest #{id} deleted." : $"Failed to delete guest #{id}.";
            return RedirectToAction(nameof(Index));
        }
    }
}
