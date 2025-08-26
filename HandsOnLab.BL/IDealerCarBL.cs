using System.Collections.Generic;
using HandsOnLab.BL.DTO;

namespace HandsOnLab.BL
{
    public interface IDealerCarBL
    {
        IEnumerable<DealerCarDTO> GetDealerCars();
        DealerCarDTO GetById(int id);

        // Insert & Update menggunakan DTO yang sama (punya DealerId, CarId, Status, ReceivedDate)
        DealerCarDTO AddDealerCar(DealerCarDTO dto);
        DealerCarDTO UpdateDealerCar(DealerCarDTO dto);

        void DeleteDealerCar(int id);

        // Filter umum
        IEnumerable<DealerCarDTO> GetByDealer(int dealerId);
        IEnumerable<DealerCarDTO> GetByCar(int carId);
        IEnumerable<DealerCarDTO> GetByStatus(string status);
    }
}
