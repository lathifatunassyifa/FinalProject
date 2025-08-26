using System;

namespace HandsOnLab.ASPCoreClient.Models
{
    public class DealerCar
    {
        public int DealerCarId { get; set; }
        public int DealerId { get; set; }
        public int CarId { get; set; }
        public string Status { get; set; } = "ACTIVE";
        public DateTime? ReceivedDate { get; set; }
    }
}
