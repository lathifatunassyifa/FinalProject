using System;

namespace HandsOnLab.ASPCoreClient.Models
{
    public class TestDrive
    {
        public int TestDriveId { get; set; }
        public int DealerCarId { get; set; }
        public int? CustomerId { get; set; }
        public int? GuestId { get; set; }
        public int? SalesPersonId { get; set; }
        public DateTime? ScheduledAt { get; set; }
        public string? Feedback { get; set; }
    }
}
