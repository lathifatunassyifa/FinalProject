using System.Collections.Generic;
using HandsOnLab.BO.Models;

namespace HandsOnLab.DAL
{
    public interface IDealerCar : ICrud<DealerCar>
    {
        IEnumerable<DealerCar> GetByDealer(int dealerId);
        IEnumerable<DealerCar> GetByCar(int carId);
        IEnumerable<DealerCar> GetByStatus(string status);
    }
}
