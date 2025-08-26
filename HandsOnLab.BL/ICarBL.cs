using System.Collections.Generic;
using HandsOnLab.BL.DTO;

namespace HandsOnLab.BL
{
    public interface ICarBL
    {
        // READ
        IEnumerable<CarDTO> GetCars();
        CarDTO GetById(int id);

        // WRITE (untuk Admin CRUD)
        CarDTO Create(CarUpsertDTO dto);
        CarDTO Update(int id, CarUpsertDTO dto);
        void Delete(int id);
    }
}
