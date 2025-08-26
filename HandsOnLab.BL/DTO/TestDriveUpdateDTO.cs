using System;

namespace HandsOnLab.BL.DTO
{
    /// <summary>
    /// DTO update dibuat PATCH-like: semua field nullable.
    /// AutoMapper akan skip member yang null.
    /// </summary>
    public class TestDriveUpdateDTO
    {
        public int? DealerId { get; set; }
        public int? GuestId { get; set; }
        public DateTime? ScheduledAt { get; set; }
        public int? SalesPersonId { get; set; }
        public string? Feedback { get; set; }

        // Tetap opsional
        public int? DealerCarId { get; set; }
    }
}
