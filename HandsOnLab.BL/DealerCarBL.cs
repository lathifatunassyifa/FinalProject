using System;
using System.Collections.Generic;
using System.Linq;
using AutoMapper;
using HandsOnLab.BL.DTO;
using HandsOnLab.BO.Models;
using HandsOnLab.DAL;

namespace HandsOnLab.BL
{
    public class DealerCarBL : IDealerCarBL
    {
        private readonly IDealerCar _dealerCarDAL;
        private readonly IMapper _mapper;

        public DealerCarBL(IDealerCar dealerCarDAL, IMapper mapper)
        {
            _dealerCarDAL = dealerCarDAL;
            _mapper = mapper;
        }

        public IEnumerable<DealerCarDTO> GetDealerCars()
        {
            var data = _dealerCarDAL.GetAll();
            return data.Select(dc => _mapper.Map<DealerCarDTO>(dc));
        }

        public DealerCarDTO GetById(int id)
        {
            var entity = _dealerCarDAL.GetById(id); // DAL akan throw jika tidak ada
            return _mapper.Map<DealerCarDTO>(entity);
        }

        public DealerCarDTO AddDealerCar(DealerCarDTO dto)
        {
            try
            {
                var entity = _mapper.Map<DealerCar>(dto);
                var added = _dealerCarDAL.Create(entity);
                return _mapper.Map<DealerCarDTO>(added);
            }
            catch (Exception ex)
            {
                throw new ArgumentException($"Error adding dealer car: {ex.Message}");
            }
        }

        public DealerCarDTO UpdateDealerCar(DealerCarDTO dto)
        {
            try
            {
                // pastikan ada
                var existing = _dealerCarDAL.GetById(dto.DealerCarId);
                if (existing == null) throw new ArgumentException("DealerCar not found.");

                // map perubahan
                existing.DealerId = dto.DealerId;
                existing.CarId = dto.CarId;
                existing.Status = dto.Status;
                existing.ReceivedDate = dto.ReceivedDate.HasValue
    ? DateOnly.FromDateTime(dto.ReceivedDate.Value)
    : (DateOnly?)null;


                var updated = _dealerCarDAL.Update(existing);
                return _mapper.Map<DealerCarDTO>(updated);
            }
            catch (Exception ex)
            {
                throw new ArgumentException($"Error updating dealer car: {ex.Message}");
            }
        }

        public void DeleteDealerCar(int id)
        {
            try
            {
                _dealerCarDAL.Delete(id);
            }
            catch (Exception ex)
            {
                throw new ArgumentException($"Error deleting dealer car: {ex.Message}");
            }
        }

        public IEnumerable<DealerCarDTO> GetByDealer(int dealerId)
        {
            var data = _dealerCarDAL.GetByDealer(dealerId);
            return data.Select(dc => _mapper.Map<DealerCarDTO>(dc));
        }

        public IEnumerable<DealerCarDTO> GetByCar(int carId)
        {
            var data = _dealerCarDAL.GetByCar(carId);
            return data.Select(dc => _mapper.Map<DealerCarDTO>(dc));
        }

        public IEnumerable<DealerCarDTO> GetByStatus(string status)
        {
            var data = _dealerCarDAL.GetByStatus(status);
            return data.Select(dc => _mapper.Map<DealerCarDTO>(dc));
        }
    }
}
