using System;

namespace HandsOnLab.WebFormClient.Models
{
    public class DealerCar
    {
        public int DealerCarId { get; set; }
        public int DealerId { get; set; }
        public int CarId { get; set; }
        public string Status { get; set; }
        public DateTime ReceivedDate { get; set; }
    }
}
