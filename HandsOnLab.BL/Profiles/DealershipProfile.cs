using AutoMapper;
using HandsOnLab.BO.Models;
using HandsOnLab.BL.DTO;

namespace HandsOnLab.BL.Profiles
{
    public class DealershipProfile : Profile
    {
        public DealershipProfile()
        {
            // ---------------- Cars ----------------
            CreateMap<Car, CarDTO>();
            CreateMap<CarDTO, Car>()
                .ForMember(d => d.DealerCars, o => o.Ignore());
            CreateMap<CarUpsertDTO, Car>()
                .ForMember(d => d.CarId, o => o.Ignore())
                .ForMember(d => d.DealerCars, o => o.Ignore());

            // ---------------- Dealers -------------
            CreateMap<Dealer, DealerDTO>();
            CreateMap<DealerDTO, Dealer>()
                .ForMember(d => d.SalesPeople, o => o.Ignore())
                .ForMember(d => d.DealerCars, o => o.Ignore());

            // ---------------- DealerCars ----------
            CreateMap<DealerCar, DealerCarDTO>();
            CreateMap<DealerCarDTO, DealerCar>()
                .ForMember(d => d.Car, o => o.Ignore())
                .ForMember(d => d.Dealer, o => o.Ignore())
                .ForMember(d => d.TestDrives, o => o.Ignore())
                .ForMember(d => d.Lois, o => o.Ignore());

            // ---------------- Guests --------------
            CreateMap<Guest, GuestDTO>();
            CreateMap<GuestInsertDTO, Guest>()
                .ForMember(d => d.GuestId, o => o.Ignore())
                .ForMember(d => d.ConsultHistories, o => o.Ignore())
                .ForMember(d => d.TestDrives, o => o.Ignore());

            // ---------------- TestDrives ----------
            CreateMap<TestDrive, TestDriveDTO>();

            CreateMap<TestDriveDTO, TestDrive>()
                .ForMember(d => d.Customer, o => o.Ignore())
                .ForMember(d => d.DealerCar, o => o.Ignore())
                .ForMember(d => d.Guest, o => o.Ignore())
                .ForMember(d => d.SalesPerson, o => o.Ignore());

            // INSERT: map DealerCarId hanya ketika ada & > 0
            CreateMap<TestDriveInsertDTO, TestDrive>()
                .ForMember(d => d.TestDriveId, o => o.Ignore())
                .ForMember(d => d.Customer, o => o.Ignore())
                .ForMember(d => d.DealerCar, o => o.Ignore())
                .ForMember(d => d.Guest, o => o.Ignore())
                .ForMember(d => d.SalesPerson, o => o.Ignore())
                .ForMember(d => d.DealerCarId, o => o.Condition((src, dest, srcMember) =>
                    srcMember != null && (srcMember is int i ? i > 0 : true)));

            // UPDATE: PATCH-like, skip null; DealerCarId hanya jika ada & > 0
            var tdUpd = CreateMap<TestDriveUpdateDTO, TestDrive>()
                .ForMember(d => d.Customer, o => o.Ignore())
                .ForMember(d => d.DealerCar, o => o.Ignore())
                .ForMember(d => d.Guest, o => o.Ignore())
                .ForMember(d => d.SalesPerson, o => o.Ignore())
                .ForMember(d => d.DealerCarId, o => o.Condition((src, dest, srcMember) =>
                    srcMember != null && (srcMember is int i ? i > 0 : true)));

            tdUpd.ForAllMembers(opt =>
                opt.Condition((src, dest, srcMember) => srcMember != null));
        }
    }
}
