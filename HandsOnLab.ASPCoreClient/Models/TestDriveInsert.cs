using System;

namespace HandsOnLab.ASPCoreClient.Models
{
    using System.ComponentModel.DataAnnotations;

    public class TestDriveInsert
    {
        [Required(ErrorMessage = "DealerCar wajib dipilih")]
        [Range(1, int.MaxValue, ErrorMessage = "DealerCar wajib dipilih")]
        public int DealerCarId { get; set; }

        [Required(ErrorMessage = "Guest wajib dipilih")]
        [Range(1, int.MaxValue, ErrorMessage = "Guest wajib dipilih")]
        public int GuestId { get; set; }

        public int? SalesPersonId { get; set; }

        [Required(ErrorMessage = "Jadwal wajib diisi")]
        public DateTime ScheduledAt { get; set; }

        public string? Feedback { get; set; }
    }
}
