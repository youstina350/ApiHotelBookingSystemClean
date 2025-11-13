namespace WebHotalApi.DTOs
{
    public class RoomDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string RoomType { get; set; }
        public bool IsAvailable { get; set; }
        public decimal PricePerNight { get; set; }

        public string ImageUrl { get; set; }
        public List<BookingDateDto> Bookings { get; set; } = new();

    }
}
