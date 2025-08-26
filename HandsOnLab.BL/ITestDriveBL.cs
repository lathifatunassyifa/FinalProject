using System;
using System.Collections.Generic;
using HandsOnLab.BL.DTO;

namespace HandsOnLab.BL
{
    public interface ITestDriveBL
    {
        IEnumerable<TestDriveDTO> GetAll();
        TestDriveDTO GetById(int id);
        TestDriveDTO Insert(TestDriveInsertDTO dto);
        TestDriveDTO Update(int id, TestDriveUpdateDTO dto);
        void Delete(int id);

        // opsional tambahan (kalau mau dipakai di UI/API)
        IEnumerable<TestDriveDTO> GetByDealer(int dealerId);
        IEnumerable<TestDriveDTO> GetBySalesPerson(int salesPersonId);
        IEnumerable<TestDriveDTO> GetByCustomer(int customerId);
        IEnumerable<TestDriveDTO> GetByGuest(int guestId);
        IEnumerable<TestDriveDTO> GetUpcoming(DateTime fromInclusive);

        TestDriveDTO Reschedule(int testDriveId, DateTime newSchedule);
        TestDriveDTO UpdateFeedback(int testDriveId, string feedback);
    }
}
