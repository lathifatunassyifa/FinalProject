namespace HandsOnLab.ASPCoreClient.Models
{
    public class Car
    {
        public int CarId { get; set; }
        public string Model { get; set; } = string.Empty;
        public int Year { get; set; }
        public string Color { get; set; } = string.Empty;
    }
}
