using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using HandsOnLab.ASPCoreClient.Models;

namespace HandsOnLab.ASPCoreClient.Controllers
{
    public class TestDrivesController : Controller
    {
        private readonly ITestDriveService _td;
        private readonly IDealerService _dealers;
        private readonly IDealerCarService _dealerCars;
        private readonly IGuestService _guests;

        public TestDrivesController(
            ITestDriveService td,
            IDealerService dealers,
            IDealerCarService dealerCars,
            IGuestService guests)
        {
            _td = td; _dealers = dealers; _dealerCars = dealerCars; _guests = guests;
        }

        // GET /TestDrives
        public async Task<IActionResult> Index(string q = "")
        {
            var data = await _td.GetAllAsync();
            data = data.OrderByDescending(x => x.ScheduledAt ?? DateTime.MinValue).ToList();

            // Ambil data relasi untuk nama dealer dan guest
            var dealerCars = await _dealerCars.GetAllAsync();
            var dealers = await _dealers.GetAllAsync();
            var guests = await _guests.GetAllAsync();
            ViewBag.DealerCars = dealerCars;
            ViewBag.Dealers = dealers;
            ViewBag.Guests = guests;

            if (!string.IsNullOrWhiteSpace(q))
            {
                var qLower = q.ToLower();
                data = data.Where(td =>
                    // Search by guest name
                    (guests.FirstOrDefault(g => g.GuestId == td.GuestId)?.FullName.ToLower().Contains(qLower) == true)
                    // Search by dealer name
                    || (dealerCars.FirstOrDefault(x => x.DealerCarId == td.DealerCarId) is var dc && dc != null &&
                        dealers.FirstOrDefault(d => d.DealerId == dc.DealerId)?.DealerName.ToLower().Contains(qLower) == true)
                    // Search by date
                    || ($"{td.ScheduledAt:yyyy-MM-dd HH:mm}".Contains(qLower))
                ).ToList();
            }

            return View(data);
        }

        // GET /TestDrives/Create
        public async Task<IActionResult> Create()
        {
            await FillDropdowns();
            return View(new TestDriveInsert { ScheduledAt = DateTime.Now.AddHours(1) });
        }

        // POST /TestDrives/Create
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TestDriveInsert body)
        {
            if (!ModelState.IsValid)
            {
                await FillDropdowns();
                return View(body);
            }
            var created = await _td.CreateAsync(body);
            TempData["msg"] = $"TestDrive #{created.TestDriveId} created.";
            return RedirectToAction(nameof(Index));
        }

        // GET /TestDrives/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var td = await _td.GetByIdAsync(id);
            if (td is null) return NotFound();
            await FillDropdowns(td);
            return View(td);
        }

        // POST /TestDrives/Edit/5
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TestDrive body)
        {
            if (id != body.TestDriveId) return BadRequest();
            if (!ModelState.IsValid)
            {
                await FillDropdowns(body);
                return View(body);
            }

            var updated = await _td.UpdateAsync(id, body);
            TempData["msg"] = $"TestDrive #{updated.TestDriveId} updated.";
            return RedirectToAction(nameof(Index));
        }

        // GET /TestDrives/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var td = await _td.GetByIdAsync(id);
            return td is null ? NotFound() : View(td);
        }

        // POST /TestDrives/Delete/5
        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var ok = await _td.DeleteAsync(id);
            TempData["msg"] = ok ? $"TestDrive #{id} deleted." : $"Failed to delete #{id}.";
            return RedirectToAction(nameof(Index));
        }

        // Helper isi dropdown
        private async Task FillDropdowns(TestDrive? td = null)
        {
            var dealers = await _dealers.GetAllAsync();
            ViewBag.Dealers = dealers.Select(d => new SelectListItem(d.DealerName, d.DealerId.ToString()));

            // versi sederhana: ambil semua DealerCar (atau ganti ke by-dealer kalau API kamu ada)
            var dcs = await _dealerCars.GetAllAsync();
            ViewBag.DealerCars = dcs.Select(dc =>
                new SelectListItem($"DC-{dc.DealerCarId} (Dealer:{dc.DealerId}, Car:{dc.CarId})", dc.DealerCarId.ToString()));

            var guests = await _guests.GetAllAsync();
            ViewBag.Guests = guests.Select(g => new SelectListItem($"{g.FullName} ({g.Email})", g.GuestId.ToString()));
        }
    }
}
