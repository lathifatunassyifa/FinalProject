using System;
using System.Collections.Generic;
using HandsOnLab.BL;
using HandsOnLab.BL.DTO;
using Microsoft.AspNetCore.Mvc;

namespace HandsOnLab.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GuestController : ControllerBase
    {
        private readonly IGuestBL _bl;
        public GuestController(IGuestBL bl) => _bl = bl;

        [HttpGet]
        public ActionResult<IEnumerable<GuestDTO>> GetAll()
            => Ok(_bl.GetGuests());

        [HttpGet("{id:int}")]
        public ActionResult<GuestDTO> GetById(int id)
        {
            try { return Ok(_bl.GetById(id)); }
            catch (Exception ex) when (ex.Message.Contains("not found", StringComparison.OrdinalIgnoreCase))
            { return NotFound(); }
        }

        [HttpPost]
        public ActionResult<GuestDTO> Create([FromBody] GuestInsertDTO dto)
        {
            var created = _bl.AddGuest(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.GuestId }, created);
        }

        // ====== UPDATE ======
        [HttpPut("{id:int}")]
        public ActionResult<GuestDTO> Update(int id, [FromBody] GuestDTO dto)
        {
            if (id != dto.GuestId) return BadRequest("Id mismatch.");
            try { return Ok(_bl.UpdateGuest(dto)); }
            catch (Exception ex) when (ex.Message.Contains("not found", StringComparison.OrdinalIgnoreCase))
            { return NotFound(); }
            catch (ArgumentException ex) { return BadRequest(ex.Message); }
        }

        // ====== DELETE ======
        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            try
            {
                _bl.DeleteGuest(id);
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                // kalau dari DAL terdeteksi FK constraint, pesan akan mengandung "referenced"
                if (ex.Message.Contains("referenced", StringComparison.OrdinalIgnoreCase))
                    return Conflict("Guest sedang dipakai (mis. di TestDrive) sehingga tidak bisa dihapus.");
                if (ex.Message.Contains("not found", StringComparison.OrdinalIgnoreCase))
                    return NotFound();
                return BadRequest(ex.Message);
            }
        }

        // ====== SEARCH ======
        [HttpGet("by-name")]
        public ActionResult<IEnumerable<GuestDTO>> ByName([FromQuery] string name)
            => Ok(_bl.GetGuestsByName(name ?? string.Empty));

        [HttpGet("by-phone")]
        public ActionResult<IEnumerable<GuestDTO>> ByPhone([FromQuery] string phone)
            => Ok(_bl.GetGuestsByPhone(phone ?? string.Empty));

        [HttpGet("by-email")]
        public ActionResult<IEnumerable<GuestDTO>> ByEmail([FromQuery] string email)
            => Ok(_bl.GetGuestsByEmail(email ?? string.Empty));
    }
}
    