using System;
using System.Collections.Generic;
using System.Linq;
using HandsOnLab.BO.Models;
using Microsoft.EntityFrameworkCore;

namespace HandsOnLab.DAL
{
    public class TestDriveDAL : ITestDrive
    {
        private readonly DealershipProjectContext _context;
        public TestDriveDAL(DealershipProjectContext context) => _context = context;

        public TestDrive Create(TestDrive item)
        {
            try
            {
                // XOR Customer/Guest
                if ((item.CustomerId == null && item.GuestId == null) ||
                    (item.CustomerId != null && item.GuestId != null))
                    throw new Exception("Isi salah satu: CustomerID ATAU GuestID.");

                // DealerCar wajib dipilih
                if (item.DealerCarId <= 0 || !_context.DealerCars.Any(x => x.DealerCarId == item.DealerCarId))
                    throw new Exception("DealerCar wajib dipilih & harus valid");

                // Sales optional
                if (item.SalesPersonId.HasValue)
                {
                    bool exists = _context.SalesPeople.Any(x => x.SalesPersonId == item.SalesPersonId.Value);
                    if (!exists) throw new Exception("SalesPerson not found");
                }

                if (!item.CreatedAt.HasValue)
                    item.CreatedAt = DateTime.UtcNow;

                // Cek jadwal bentrok ±60 menit
                if (HasScheduleOverlap(item.DealerCarId, item.ScheduledAt, TimeSpan.FromMinutes(60)))
                    throw new Exception("Jadwal bentrok untuk unit tersebut.");

                _context.TestDrives.Add(item);
                _context.SaveChanges();
                return item;
            }
            catch (DbUpdateException dbex)
            {
                var msg = dbex.InnerException?.InnerException?.Message
                          ?? dbex.InnerException?.Message
                          ?? dbex.Message;
                throw new Exception("EF DbUpdateException: " + msg, dbex);
            }
            catch (Exception ex)
            {
                throw new Exception("Error creating test drive: " + ex.Message, ex);
            }
        }

        public void Delete(int id)
        {
            try
            {
                var td = GetById(id);
                _context.TestDrives.Remove(td);
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new Exception("Error deleting test drive: " + ex.Message, ex);
            }
        }

        public IEnumerable<TestDrive> GetAll()
        {
            return _context.TestDrives
                           .AsNoTracking()
                           .OrderBy(t => t.ScheduledAt)
                           .ToList();
        }

        public TestDrive GetById(int id)
        {
            var result = _context.TestDrives.FirstOrDefault(t => t.TestDriveId == id);
            if (result == null) throw new Exception("Test drive not found");
            return result;
        }

        public TestDrive Update(TestDrive item)
        {
            var existing = GetById(item.TestDriveId);
            try
            {
                // DealerCar wajib dipilih
                if (item.DealerCarId <= 0 || !_context.DealerCars.Any(x => x.DealerCarId == item.DealerCarId))
                    throw new Exception("DealerCar wajib dipilih & harus valid");

                // Normalisasi SalesPersonId
                if (item.SalesPersonId.HasValue && item.SalesPersonId.Value <= 0)
                    item.SalesPersonId = null;

                if (item.SalesPersonId.HasValue)
                {
                    bool exists = _context.SalesPeople.Any(x => x.SalesPersonId == item.SalesPersonId.Value);
                    if (!exists) throw new Exception("SalesPerson not found");
                }

                // Assign
                existing.DealerCarId = item.DealerCarId;
                existing.CustomerId = item.CustomerId;
                existing.GuestId = item.GuestId;
                existing.SalesPersonId = item.SalesPersonId;
                existing.ScheduledAt = item.ScheduledAt;
                existing.Feedback = item.Feedback;

                // XOR validation
                if ((existing.CustomerId == null && existing.GuestId == null) ||
                    (existing.CustomerId != null && existing.GuestId != null))
                    throw new Exception("Isi salah satu: CustomerID ATAU GuestID.");

                _context.SaveChanges();
                return existing;
            }
            catch (Exception ex)
            {
                throw new Exception("Error updating test drive: " + ex.Message, ex);
            }
        }

        // ==== custom ====
        public IEnumerable<TestDrive> GetByDealer(int dealerId)
        {
            return _context.TestDrives
                           .Where(t => t.DealerCar.DealerId == dealerId)
                           .OrderBy(t => t.ScheduledAt)
                           .AsNoTracking()
                           .ToList();
        }

        public IEnumerable<TestDrive> GetBySalesPerson(int salesPersonId)
        {
            return _context.TestDrives
                           .Where(t => t.SalesPersonId == salesPersonId)
                           .OrderBy(t => t.ScheduledAt)
                           .AsNoTracking()
                           .ToList();
        }

        public IEnumerable<TestDrive> GetByCustomer(int customerId)
        {
            return _context.TestDrives
                           .Where(t => t.CustomerId == customerId)
                           .OrderBy(t => t.ScheduledAt)
                           .AsNoTracking()
                           .ToList();
        }

        public IEnumerable<TestDrive> GetByGuest(int guestId)
        {
            return _context.TestDrives
                           .Where(t => t.GuestId == guestId)
                           .OrderBy(t => t.ScheduledAt)
                           .AsNoTracking()
                           .ToList();
        }

        public IEnumerable<TestDrive> GetUpcoming(DateTime fromInclusive)
        {
            return _context.TestDrives
                           .Where(t => t.ScheduledAt >= fromInclusive)
                           .OrderBy(t => t.ScheduledAt)
                           .AsNoTracking()
                           .ToList();
        }

        public bool HasScheduleOverlap(int dealerCarId, DateTime scheduledAt, TimeSpan window)
        {
            var start = scheduledAt - window;
            var end = scheduledAt + window;

            return _context.TestDrives.Any(t =>
                t.DealerCarId == dealerCarId &&
                t.ScheduledAt >= start &&
                t.ScheduledAt <= end
            );
        }

        public TestDrive Reschedule(int testDriveId, DateTime newSchedule)
        {
            var entity = GetById(testDriveId);

            if (HasScheduleOverlap(entity.DealerCarId, newSchedule, TimeSpan.FromMinutes(60)))
                throw new Exception("Jadwal baru bentrok. Pilih waktu lain.");

            entity.ScheduledAt = newSchedule;
            _context.SaveChanges();
            return entity;
        }

        public TestDrive UpdateFeedback(int testDriveId, string feedback)
        {
            var entity = GetById(testDriveId);
            entity.Feedback = feedback;
            _context.SaveChanges();
            return entity;
        }
    }
}
