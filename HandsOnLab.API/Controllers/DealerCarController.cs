using HandsOnLab.BL;
using HandsOnLab.BL.DTO;
using Microsoft.AspNetCore.Mvc;

namespace HandsOnLab.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DealerCarController : ControllerBase
    {
        private readonly IDealerCarBL _bl;
        public DealerCarController(IDealerCarBL bl) => _bl = bl;

        [HttpGet]
        public ActionResult<IEnumerable<DealerCarDTO>> GetAll()
            => Ok(_bl.GetDealerCars());

        [HttpGet("{id:int}")]
        public ActionResult<DealerCarDTO> GetById(int id)
            => Ok(_bl.GetById(id));

        [HttpGet("by-dealer/{dealerId:int}")]
        public ActionResult<IEnumerable<DealerCarDTO>> ByDealer(int dealerId)
            => Ok(_bl.GetByDealer(dealerId));

        [HttpGet("by-car/{carId:int}")]
        public ActionResult<IEnumerable<DealerCarDTO>> ByCar(int carId)
            => Ok(_bl.GetByCar(carId));

        [HttpGet("by-status/{status}")]
        public ActionResult<IEnumerable<DealerCarDTO>> ByStatus(string status)
            => Ok(_bl.GetByStatus(status));
    }
}
