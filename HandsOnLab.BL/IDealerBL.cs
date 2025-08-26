using System.Collections.Generic;
using HandsOnLab.BL.DTO;

namespace HandsOnLab.BL
{
    public interface IDealerBL
    {
        IEnumerable<DealerDTO> GetDealers();
        DealerDTO GetById(int id);
    }
}
