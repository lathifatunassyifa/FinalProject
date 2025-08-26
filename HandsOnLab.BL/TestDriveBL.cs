using System;
using System.Collections.Generic;
using AutoMapper;
using HandsOnLab.BO.Models;
using HandsOnLab.DAL;
using HandsOnLab.BL.DTO;

namespace HandsOnLab.BL
{
    public class TestDriveBL : ITestDriveBL
    {
        private readonly ITestDrive _testDriveDAL;
        private readonly IMapper _mapper;

        public TestDriveBL(ITestDrive testDriveDAL, IMapper mapper)
        {
            _testDriveDAL = testDriveDAL;
            _mapper = mapper;
        }

        public IEnumerable<TestDriveDTO> GetAll()
        {
            var entities = _testDriveDAL.GetAll();
            return _mapper.Map<IEnumerable<TestDriveDTO>>(entities);
        }

        public TestDriveDTO GetById(int id)
        {
            var entity = _testDriveDAL.GetById(id);
            return _mapper.Map<TestDriveDTO>(entity);
        }

        public IEnumerable<TestDriveDTO> GetByDealer(int dealerId)
        {
            var entities = _testDriveDAL.GetByDealer(dealerId);
            return _mapper.Map<IEnumerable<TestDriveDTO>>(entities);
        }

        public IEnumerable<TestDriveDTO> GetBySalesPerson(int salesPersonId)
        {
            var entities = _testDriveDAL.GetBySalesPerson(salesPersonId);
            return _mapper.Map<IEnumerable<TestDriveDTO>>(entities);
        }

        public IEnumerable<TestDriveDTO> GetByCustomer(int customerId)
        {
            var entities = _testDriveDAL.GetByCustomer(customerId);
            return _mapper.Map<IEnumerable<TestDriveDTO>>(entities);
        }

        public IEnumerable<TestDriveDTO> GetByGuest(int guestId)
        {
            var entities = _testDriveDAL.GetByGuest(guestId);
            return _mapper.Map<IEnumerable<TestDriveDTO>>(entities);
        }

        public IEnumerable<TestDriveDTO> GetUpcoming(DateTime fromInclusive)
        {
            var entities = _testDriveDAL.GetUpcoming(fromInclusive);
            return _mapper.Map<IEnumerable<TestDriveDTO>>(entities);
        }

        public TestDriveDTO Reschedule(int testDriveId, DateTime newSchedule)
        {
            var entity = _testDriveDAL.Reschedule(testDriveId, newSchedule);
            return _mapper.Map<TestDriveDTO>(entity);
        }

        public TestDriveDTO UpdateFeedback(int testDriveId, string feedback)
        {
            var entity = _testDriveDAL.UpdateFeedback(testDriveId, feedback);
            return _mapper.Map<TestDriveDTO>(entity);
        }

        public TestDriveDTO Insert(TestDriveInsertDTO dto)
        {
            if (dto.DealerCarId <= 0)
                throw new Exception("DealerCar wajib dipilih");

            var entity = _mapper.Map<TestDrive>(dto);
            var createdEntity = _testDriveDAL.Create(entity);
            return _mapper.Map<TestDriveDTO>(createdEntity);
        }

        public TestDriveDTO Update(int id, TestDriveUpdateDTO dto)
        {
            if (dto.DealerCarId <= 0)
                throw new Exception("DealerCar wajib dipilih");

            var entity = _mapper.Map<TestDrive>(dto);
            entity.TestDriveId = id;
            var updatedEntity = _testDriveDAL.Update(entity);
            return _mapper.Map<TestDriveDTO>(updatedEntity);
        }

        public void Delete(int id)
        {
            _testDriveDAL.Delete(id);
        }
    }
}
