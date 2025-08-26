using System;
using System.Collections.Generic;
using System.Linq;
using HandsOnLab.BO.Models;

namespace HandsOnLab.DAL
{
    public class DealerDAL : IDealer
    {
        private readonly DealershipProjectContext _context;
        public DealerDAL(DealershipProjectContext context) => _context = context;

        public Dealer Create(Dealer item)
        {
            try
            {
                _context.Dealers.Add(item);
                _context.SaveChanges();
                return item;
            }
            catch (Exception ex)
            {
                throw new Exception("Error creating dealer: " + ex.Message);
            }
        }

        public void Delete(int id)
        {
            try
            {
                var dealer = GetById(id);
                _context.Dealers.Remove(dealer);
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new Exception("Error deleting dealer: " + ex.Message);
            }
        }

        public IEnumerable<Dealer> GetAll()
        {
            var q = from d in _context.Dealers
                    orderby d.DealerName ascending
                    select d;
            return q.ToList();
        }

        public Dealer GetById(int id)
        {
            var result = _context.Dealers.FirstOrDefault(d => d.DealerId == id);
            if (result == null) throw new Exception("Dealer not found");
            return result;
        }

        public Dealer Update(Dealer item)
        {
            var existing = GetById(item.DealerId);
            try
            {
                existing.DealerName = item.DealerName;
                existing.Address = item.Address;
                _context.SaveChanges();
                return existing;
            }
            catch (Exception ex)
            {
                throw new Exception("Error updating dealer: " + ex.Message);
            }
        }
    }
}
