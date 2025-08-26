using System;

namespace HandsOnLab.BL.DTO
{
    /// <summary>
    /// DTO untuk membuat TestDrive (UI tidak memilih DealerCar).
    /// DealerCarId dibuat opsional.
    /// </summary>
    public class TestDriveInsertDTO
    {
        public int DealerId { get; set; }
        public int GuestId { get; set; }
        public DateTime ScheduledAt { get; set; }

        public int? SalesPersonId { get; set; }
        public string? Feedback { get; set; }

        // Optional: biarkan null/0 kalau UI tidak kirim unit
        public int? DealerCarId { get; set; }
    }
}
