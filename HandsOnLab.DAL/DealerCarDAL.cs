using System;
using System.Collections.Generic;
using System.Linq;
using HandsOnLab.BO.Models;

namespace HandsOnLab.DAL
{
    public class DealerCarDAL : IDealerCar
    {
        private readonly DealershipProjectContext _context;
        public DealerCarDAL(DealershipProjectContext context) => _context = context;

        public DealerCar Create(DealerCar item)
        {
            try
            {
                // FK minimal check
                if (!_context.Dealers.Any(d => d.DealerId == item.DealerId))
                    throw new Exception("Dealer not found");
                if (!_context.Cars.Any(c => c.CarId == item.CarId))
                    throw new Exception("Car not found");

                _context.DealerCars.Add(item);
                _context.SaveChanges();
                return item;
            }
            catch (Exception ex)
            {
                throw new Exception("Error creating dealer car: " + ex.Message);
            }
        }

        public void Delete(int id)
        {
            try
            {
                var entity = GetById(id);
                _context.DealerCars.Remove(entity);
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new Exception("Error deleting dealer car: " + ex.Message);
            }
        }

        public IEnumerable<DealerCar> GetAll()
        {
            var q = from dc in _context.DealerCars
                    orderby dc.Status ascending, dc.ReceivedDate descending
                    select dc;
            return q.ToList();
        }

        public DealerCar GetById(int id)
        {
            var result = _context.DealerCars.FirstOrDefault(dc => dc.DealerCarId == id);
            if (result == null) throw new Exception("DealerCar not found");
            return result;
        }

        public DealerCar Update(DealerCar item)
        {
            var existing = GetById(item.DealerCarId);
            try
            {
                // optional: validate FK changes
                if (existing.DealerId != item.DealerId &&
                    !_context.Dealers.Any(d => d.DealerId == item.DealerId))
                    throw new Exception("Dealer not found");

                if (existing.CarId != item.CarId &&
                    !_context.Cars.Any(c => c.CarId == item.CarId))
                    throw new Exception("Car not found");

                existing.DealerId = item.DealerId;
                existing.CarId = item.CarId;
                existing.Status = item.Status;
                existing.ReceivedDate = item.ReceivedDate;

                _context.SaveChanges();
                return existing;
            }
            catch (Exception ex)
            {
                throw new Exception("Error updating dealer car: " + ex.Message);
            }
        }

        // ==== custom methods ====
        public IEnumerable<DealerCar> GetByDealer(int dealerId)
        {
            var q = from dc in _context.DealerCars
                    where dc.DealerId == dealerId
                    orderby dc.Status, dc.ReceivedDate descending
                    select dc;
            return q.ToList();
        }

        public IEnumerable<DealerCar> GetByCar(int carId)
        {
            var q = from dc in _context.DealerCars
                    where dc.CarId == carId
                    orderby dc.ReceivedDate descending
                    select dc;
            return q.ToList();
        }

        public IEnumerable<DealerCar> GetByStatus(string status)
        {
            status = status?.Trim();
            var q = from dc in _context.DealerCars
                    where dc.Status.ToLower() == status.ToLower()
                    orderby dc.ReceivedDate descending
                    select dc;
            return q.ToList();
        }
    }
}
