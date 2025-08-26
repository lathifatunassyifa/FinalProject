namespace HandsOnLab.ASPCoreClient.Models
{
    public class Guest
    {
        public int GuestId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Notes { get; set; }
    }
}
