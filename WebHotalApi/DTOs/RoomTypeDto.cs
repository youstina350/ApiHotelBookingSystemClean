namespace WebHotalApi.DTOs
{
    public class RoomTypeDto
    {
        public int Id { get; set; }
        public string TypeName { get; set; }
        public decimal PricePerNight { get; set; }
        public int AvailableCount { get; set; }
    }
}
