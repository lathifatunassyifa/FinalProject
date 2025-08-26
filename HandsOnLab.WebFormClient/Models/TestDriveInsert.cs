using System;

namespace HandsOnLab.WebFormClient.Models
{
    public class TestDriveInsert
    {
        public int DealerCarId { get; set; }

        // biarkan opsional supaya tidak wajib dikirim saat null
        public int? CustomerId { get; set; }     // biasanya null untuk flow guest
        public int? GuestId { get; set; }        // diisi dengan ID guest yang baru dibuat
        public int? SalesPersonId { get; set; }  // boleh null (sesuai Pilihan A)

        public DateTime ScheduledAt { get; set; }
        public string Feedback { get; set; }
    }
}
