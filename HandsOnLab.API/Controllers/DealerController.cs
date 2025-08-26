using HandsOnLab.BL;
using HandsOnLab.BL.DTO;
using Microsoft.AspNetCore.Mvc;

namespace HandsOnLab.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DealerController : ControllerBase
    {
        private readonly IDealerBL _bl;
        public DealerController(IDealerBL bl) => _bl = bl;

        [HttpGet]
        public ActionResult<IEnumerable<DealerDTO>> GetAll()
            => Ok(_bl.GetDealers());

        [HttpGet("{id:int}")]
        public ActionResult<DealerDTO> GetById(int id)
            => Ok(_bl.GetById(id));
    }
}
