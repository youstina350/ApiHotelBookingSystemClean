using System.ComponentModel.DataAnnotations;

namespace WebHotalApi.DTOs
{
    public class BookingCreateDto
    {
        [Required]
        public int RoomId { get; set; }

        [Required]
        public DateTime CheckInDate { get; set; }

        [Required]
        public DateTime CheckOutDate { get; set; }

        [Required]
        public string PaymentToken { get; set; } // ده بيجي بعد الدفع من Stripe
    }
}
