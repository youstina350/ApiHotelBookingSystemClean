using System.ComponentModel.DataAnnotations;

namespace WebHotalApi.Model
{
    public class RoomType
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string TypeName { get; set; }

        [Required]
        public decimal PricePerNight { get; set; }

        [Required]
        public int AvailableCount { get; set; } // عدد الغرف المتاحة من النوع ده

        public ICollection<Room> Rooms { get; set; }
    }
}
