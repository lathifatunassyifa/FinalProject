namespace HandsOnLab.ASPCoreClient.Models
{
    public class Dealer
    {
        public int DealerId { get; set; }
        public string DealerName { get; set; } = string.Empty;
        public string? Address { get; set; }
    }
}
