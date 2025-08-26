using System;
using System.Collections.Generic;
using HandsOnLab.BO.Models;

namespace HandsOnLab.DAL
{
    public interface ITestDrive
    {
        TestDrive Create(TestDrive item);
        TestDrive Update(TestDrive item);
        void Delete(int id);

        IEnumerable<TestDrive> GetAll();
        TestDrive GetById(int id);

        // custom
        IEnumerable<TestDrive> GetByDealer(int dealerId);
        IEnumerable<TestDrive> GetBySalesPerson(int salesPersonId);
        IEnumerable<TestDrive> GetByCustomer(int customerId);
        IEnumerable<TestDrive> GetByGuest(int guestId);
        IEnumerable<TestDrive> GetUpcoming(DateTime fromInclusive);

        bool HasScheduleOverlap(int dealerCarId, DateTime scheduledAt, TimeSpan window);
        TestDrive Reschedule(int testDriveId, DateTime newSchedule);
        TestDrive UpdateFeedback(int testDriveId, string feedback);
    }
}
