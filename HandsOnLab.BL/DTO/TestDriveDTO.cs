using System;

namespace HandsOnLab.BL.DTO
{
    public class TestDriveDTO
    {
        public int TestDriveId { get; set; }

        // Biarkan opsional agar konsisten dengan flow tanpa DealerCar
        public int? DealerCarId { get; set; }

        public int DealerId { get; set; }
        public int? CustomerId { get; set; }
        public int? GuestId { get; set; }
        public int? SalesPersonId { get; set; }

        public DateTime ScheduledAt { get; set; }
        public string Feedback { get; set; } = string.Empty;
    }
}
