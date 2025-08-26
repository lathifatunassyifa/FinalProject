using System;
using System.Collections.Generic;
using System.Linq;
using HandsOnLab.BL.DTO;
using HandsOnLab.DAL;
using HandsOnLab.BO.Models; 

namespace HandsOnLab.BL
{
    public class CarBL : ICarBL
    {
        private readonly ICar _carDAL;
        public CarBL(ICar carDAL) => _carDAL = carDAL;

        // READ
        public IEnumerable<CarDTO> GetCars()
        {
            var cars = _carDAL.GetAll();
            return cars.Select(c => new CarDTO
            {
                CarId = c.CarId,
                Model = c.Model,
                Year = c.Year,     // short -> int: OK
                Color = c.Color
            });
        }

        public CarDTO GetById(int id)
        {
            var car = _carDAL.GetById(id); 
            return new CarDTO
            {
                CarId = car.CarId,
                Model = car.Model,
                Year = car.Year,  
                Color = car.Color
            };
        }

        // WRITE
        public CarDTO Create(CarUpsertDTO dto)
        {
            if (dto == null) throw new ArgumentException("Payload tidak boleh null.");
            if (string.IsNullOrWhiteSpace(dto.Model)) throw new ArgumentException("Model wajib diisi.");
            if (dto.Year <= 0) throw new ArgumentException("Year harus > 0.");
            if (string.IsNullOrWhiteSpace(dto.Color)) throw new ArgumentException("Color wajib diisi.");

            var entity = new Car
            {
                Model = dto.Model.Trim(),
                Year = (short)dto.Year,   
                Color = dto.Color.Trim()
            };

            var created = _carDAL.Create(entity);

            return new CarDTO
            {
                CarId = created.CarId,
                Model = created.Model,
                Year = created.Year,      
                Color = created.Color
            };
        }

        public CarDTO Update(int id, CarUpsertDTO dto)
        {
            if (dto == null) throw new ArgumentException("Payload tidak boleh null.");

            var existing = _carDAL.GetById(id);
            if (existing == null) throw new ArgumentException("Car tidak ditemukan.");

            if (string.IsNullOrWhiteSpace(dto.Model)) throw new ArgumentException("Model wajib diisi.");
            if (dto.Year <= 0) throw new ArgumentException("Year harus > 0.");
            if (string.IsNullOrWhiteSpace(dto.Color)) throw new ArgumentException("Color wajib diisi.");

            existing.Model = dto.Model.Trim();
            existing.Year = (short)dto.Year; 
            existing.Color = dto.Color.Trim();

            var updated = _carDAL.Update(existing);

            return new CarDTO
            {
                CarId = updated.CarId,
                Model = updated.Model,
                Year = updated.Year,       
                Color = updated.Color
            };
        }

        public void Delete(int id) => _carDAL.Delete(id);
    }
}
