#nullable enable
using System;

namespace HandsOnLab.BO.Models
{
    public partial class TestDrive
    {
        public int TestDriveId { get; set; }

        // Foreign Keys
        public int DealerCarId { get; set; }
        public int? CustomerId { get; set; }
        public int? GuestId { get; set; }

        // ⬇️ Sales optional (nullable)
        public int? SalesPersonId { get; set; }

        public DateTime ScheduledAt { get; set; }
        public string? Feedback { get; set; }
        public DateTime? CreatedAt { get; set; }

        // ======= Navigation properties (harus ada karena dipakai di OnModelCreating) =======
        public virtual Customer? Customer { get; set; }
        public virtual DealerCar? DealerCar { get; set; } = null!;
        public virtual Guest? Guest { get; set; }
        public virtual SalesPerson? SalesPerson { get; set; }
    }
}
