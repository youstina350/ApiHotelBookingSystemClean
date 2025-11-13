using System.ComponentModel.DataAnnotations;

namespace WebHotalApi.DTOs
{
    public class RoomTypeCreateDto
    {
        [Required]
        [MaxLength(100)]
        public string TypeName { get; set; }

        [Required]
        [Range(1, 10000)]
        public decimal PricePerNight { get; set; }

        [Required]
        [Range(1, 100)]
        public int AvailableCount { get; set; }
    }
}
