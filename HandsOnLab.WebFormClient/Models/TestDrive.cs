using System;

namespace HandsOnLab.WebFormClient.Models
{
    public class TestDrive
    {
        public int TestDriveId { get; set; }
        public int DealerCarId { get; set; }

        public int? CustomerId { get; set; }     // <- nullable
        public int? GuestId { get; set; }        // <- nullable
        public int? SalesPersonId { get; set; }  // <- nullable

        public DateTime ScheduledAt { get; set; }
        public string Feedback { get; set; }

        public DateTime? CreatedAt { get; set; } // kalau API kirim, biarkan nullable
    }
}
