using System;
using System.Collections.Generic;
using System.Linq;
using HandsOnLab.BO.Models;

namespace HandsOnLab.DAL
{
    public class CarDAL : ICar
    {
        private readonly DealershipProjectContext _context;
        public CarDAL(DealershipProjectContext context) => _context = context;

        public Car Create(Car item)
        {
            try
            {
                _context.Cars.Add(item);
                _context.SaveChanges();
                return item;
            }
            catch (Exception ex)
            {
                throw new Exception("Error creating car: " + ex.Message);
            }
        }

        public void Delete(int id)
        {
            try
            {
                var car = GetById(id);
                _context.Cars.Remove(car);
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new Exception("Error deleting car: " + ex.Message);
            }
        }

        public IEnumerable<Car> GetAll()
        {
            var cars = from c in _context.Cars
                       orderby c.Model ascending, c.Color ascending
                       select c;
            return cars.ToList();
        }

        public Car GetById(int id)
        {
            var result = _context.Cars.FirstOrDefault(c => c.CarId == id);
            if (result == null) throw new Exception("Car not found");
            return result;
        }

        public Car Update(Car item)
        {
            var existing = GetById(item.CarId);
            try
            {
                existing.Model = item.Model;
                existing.Color = item.Color;
                existing.Year = item.Year;
                _context.SaveChanges();
                return existing;
            }
            catch (Exception ex)
            {
                throw new Exception("Error updating car: " + ex.Message);
            }
        }
    }
}
