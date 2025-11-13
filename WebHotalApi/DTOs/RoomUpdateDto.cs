using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace WebHotalApi.DTOs
{
    public class RoomUpdateDto
    {
        [Required]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        [Required]
        public int RoomTypeId { get; set; }

        

        public bool IsAvailable { get; set; }

        public IFormFile? Image { get; set; }
    }
}
