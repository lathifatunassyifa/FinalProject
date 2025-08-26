using System.Collections.Generic;
using System.Linq;
using HandsOnLab.BL.DTO;
using HandsOnLab.DAL;

namespace HandsOnLab.BL
{
    public class DealerBL : IDealerBL
    {
        private readonly IDealer _dealerDAL;
        public DealerBL(IDealer dealerDAL) => _dealerDAL = dealerDAL;

        public IEnumerable<DealerDTO> GetDealers()
        {
            var dealers = _dealerDAL.GetAll();
            return dealers.Select(d => new DealerDTO
            {
                DealerId = d.DealerId,
                DealerName = d.DealerName,
                Address = d.Address
            });
        }

        public DealerDTO GetById(int id)
        {
            var dealer = _dealerDAL.GetById(id); // akan throw Exception dari DAL jika tidak ada
            return new DealerDTO
            {
                DealerId = dealer.DealerId,
                DealerName = dealer.DealerName,
                Address = dealer.Address
            };
        }
    }
}
