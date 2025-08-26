using System;
using System.ComponentModel.DataAnnotations;

namespace HandsOnLab.ASPCoreClient.Models
{
    public class TestDriveUpdate
    {
        [Required]
        public int TestDriveId { get; set; }

        [Required]
        public int DealerCarId { get; set; }

        [Required]
        public int GuestId { get; set; }

        public int? SalesPersonId { get; set; }

        [Required]
        public DateTime ScheduledAt { get; set; }

        public string? Feedback { get; set; }
    }
}
