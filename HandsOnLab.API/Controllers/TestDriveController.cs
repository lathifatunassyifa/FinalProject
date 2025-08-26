using Microsoft.AspNetCore.Mvc;
using HandsOnLab.BL;
using HandsOnLab.BL.DTO;

namespace HandsOnLab.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestDriveController : ControllerBase
    {
        private readonly ITestDriveBL _bl;

        public TestDriveController(ITestDriveBL bl)
        {
            _bl = bl;
        }

        // GET: api/TestDrive
        [HttpGet]
        public ActionResult<IEnumerable<TestDriveDTO>> Get()
        {
            var data = _bl.GetAll();
            return Ok(data);
        }

        // GET: api/TestDrive/5
        [HttpGet("{id:int}")]
        public ActionResult<TestDriveDTO> GetById(int id)
        {
            var data = _bl.GetById(id);
            if (data == null)
                return NotFound();
            return Ok(data);
        }

        // ✅ Tambahan baru
        // GET: api/TestDrive/by-guest/5
        [HttpGet("by-guest/{guestId:int}")]
        public ActionResult<IEnumerable<TestDriveDTO>> GetByGuest(int guestId)
        {
            var data = _bl.GetAll()
                          .Where(td => td.GuestId == guestId)
                          .ToList();
            return Ok(data);
        }

        // POST: api/TestDrive
        [HttpPost]
        public ActionResult<TestDriveDTO> Post([FromBody] TestDriveInsertDTO dto)
        {
            var created = _bl.Insert(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.TestDriveId }, created);
        }

        // PUT: api/TestDrive/5
        [HttpPut("{id:int}")]
        public ActionResult<TestDriveDTO> Put(int id, [FromBody] TestDriveUpdateDTO dto)
        {
            var updated = _bl.Update(id, dto);
            return Ok(updated);
        }

        // DELETE: api/TestDrive/5
        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            _bl.Delete(id);
            return NoContent();
        }
    }
}
