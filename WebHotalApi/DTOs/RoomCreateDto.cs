using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace WebHotalApi.DTOs
{
    public class RoomCreateDto
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        [Required(ErrorMessage = "Room type is required")]
        public int RoomTypeId { get; set; }

   

        [Required(ErrorMessage = "Image is required")]
        public IFormFile Image { get; set; }
    }
}
