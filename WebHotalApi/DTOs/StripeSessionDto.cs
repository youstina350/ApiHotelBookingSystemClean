namespace WebHotalApi.DTOs
{
    public class StripeSessionDto
    {
        public int RoomId { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
    }
}
