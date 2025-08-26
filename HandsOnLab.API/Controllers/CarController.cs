using Microsoft.AspNetCore.Mvc;
using HandsOnLab.BL;
using HandsOnLab.BL.DTO;

namespace HandsOnLab.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CarController : ControllerBase
    {
        private readonly ICarBL _carBL;
        public CarController(ICarBL carBL) => _carBL = carBL;

        [HttpGet]
        public ActionResult<IEnumerable<CarDTO>> Get() => Ok(_carBL.GetCars());

        [HttpGet("{id:int}")]
        public ActionResult<CarDTO> GetById(int id) => Ok(_carBL.GetById(id));

        [HttpPost]
        public ActionResult<CarDTO> Post([FromBody] CarUpsertDTO dto)
        {
            var created = _carBL.Create(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.CarId }, created);
        }

        [HttpPut("{id:int}")]
        public ActionResult<CarDTO> Put(int id, [FromBody] CarUpsertDTO dto)
        {
            var updated = _carBL.Update(id, dto);
            return Ok(updated);
        }

        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            _carBL.Delete(id);
            return NoContent();
        }
    }
}
