namespace HandsOnLab.BL.DTO
{
    public class CarUpsertDTO
    {
        public string Model { get; set; } = default!;
        public int Year { get; set; }
        public string Color { get; set; } = default!;
    }
}
