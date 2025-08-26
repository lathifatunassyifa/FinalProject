using System;
using System.Collections.Generic;
using System.Linq;
using HandsOnLab.BO.Models;
using Microsoft.EntityFrameworkCore;

namespace HandsOnLab.DAL
{
    public class GuestDAL : IGuest
    {
        private readonly DealershipProjectContext _context;
        public GuestDAL(DealershipProjectContext context) => _context = context;

        public Guest Create(Guest item)
        {
            try
            {
                _context.Guests.Add(item);
                _context.SaveChanges();
                return item;
            }
            catch (Exception ex)
            {
                throw new Exception("Error creating guest: " + ex.Message);
            }
        }

        public void Delete(int id)
        {
            try
            {
                var g = GetById(id);
                _context.Guests.Remove(g);
                _context.SaveChanges();
            }
            catch (DbUpdateException ex)
            {
                // biasanya terjadi saat masih direferensikan (FK)
                throw new Exception("Cannot delete guest because it is referenced by other data. " + ex.Message);
            }
            catch (Exception ex)
            {
                throw new Exception("Error deleting guest: " + ex.Message);
            }
        }

        public IEnumerable<Guest> GetAll()
        {
            var q = from g in _context.Guests
                    orderby g.FullName
                    select g;
            return q.ToList();
        }

        public Guest GetById(int id)
        {
            var result = _context.Guests.FirstOrDefault(g => g.GuestId == id);
            if (result == null) throw new Exception("Guest not found");
            return result;
        }

        public Guest Update(Guest item)
        {
            var existing = GetById(item.GuestId);
            try
            {
                existing.FullName = item.FullName;
                existing.Phone = item.Phone;
                existing.Email = item.Email;
                existing.Notes = item.Notes;
                _context.SaveChanges();
                return existing;
            }
            catch (Exception ex)
            {
                throw new Exception("Error updating guest: " + ex.Message);
            }
        }

        // ==== custom ====
        public IEnumerable<Guest> GetByName(string name)
        {
            name = name?.Trim() ?? "";
            var q = from g in _context.Guests
                    where g.FullName.Contains(name)
                    orderby g.FullName
                    select g;
            return q.ToList(); // return kosong kalau tidak ada
        }

        public IEnumerable<Guest> GetByPhone(string phone)
        {
            phone = phone?.Trim() ?? "";
            return _context.Guests
                .Where(g => (g.Phone ?? "").Contains(phone))
                .OrderBy(g => g.FullName)
                .ToList();
        }

        public IEnumerable<Guest> GetByEmail(string email)
        {
            email = email?.Trim() ?? "";
            return _context.Guests
                .Where(g => (g.Email ?? "").Contains(email))
                .OrderBy(g => g.FullName)
                .ToList();
        }
    }
}
