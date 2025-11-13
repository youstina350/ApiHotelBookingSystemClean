using Microsoft.AspNetCore.Mvc;
using WebHotalApi.DTOs;
using WebHotalApi.Model;
using WebHotalApi.Services;

namespace WebHotalApi.Controllers
{
    [ApiController]
    [Route("api/room")]
    public class RoomController : ControllerBase
    {
        private readonly IRoomRepository _roomRepository;
        private readonly IWebHostEnvironment _env;

        public RoomController(IRoomRepository roomRepository, IWebHostEnvironment env)
        {
            _roomRepository = roomRepository;
            _env = env;
        }

        // ✅ البحث عن غرف
        [HttpPost("search")]
        public async Task<IActionResult> Search([FromBody] RoomSearchDto dto)
        {
            if (dto == null) return BadRequest("Invalid search data");

            dto.Page ??= 1;
            dto.PageSize ??= 0;

            var result = await _roomRepository.SearchRoomsAsync(dto);

            var roomsDto = result.Items.Select(r => new RoomDto
            {
                Id = r.Id,
                Name = r.Name,
                RoomType = r.RoomType.TypeName,
                PricePerNight = r.RoomType.PricePerNight,
                IsAvailable = r.IsAvailable,
                ImageUrl = GetFullImageUrl(r.ImageUrl),
                Bookings = r.Bookings?
                    .Where(b => b.CheckOutDate >= DateTime.UtcNow)
                    .OrderBy(b => b.CheckInDate)
                    .Select(b => new BookingDateDto
                    {
                        CheckInDate = b.CheckInDate,
                        CheckOutDate = b.CheckOutDate
                    }).ToList()
            });

            return Ok(new
            {
                items = roomsDto,
                totalCount = result.TotalCount
            });
        }

        // ✅ كل الغرف
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var rooms = await _roomRepository.GetAllRoomsAsync();

            var result = rooms.Select(r => new RoomDto
            {
                Id = r.Id,
                Name = r.Name,
                RoomType = r.RoomType.TypeName,
                PricePerNight = r.RoomType.PricePerNight,
                IsAvailable = r.IsAvailable,
                ImageUrl = GetFullImageUrl(r.ImageUrl),
                Bookings = r.Bookings?
                    .Where(b => b.CheckOutDate >= DateTime.UtcNow)
                    .OrderBy(b => b.CheckInDate)
                    .Select(b => new BookingDateDto
                    {
                        CheckInDate = b.CheckInDate,
                        CheckOutDate = b.CheckOutDate
                    }).ToList()
            });

            return Ok(result);
        }

        // ✅ أنواع الغرف
        [HttpGet("types")]
        public async Task<IActionResult> GetTypes()
            => Ok(await _roomRepository.GetRoomTypesAsync());

        // ✅ إنشاء غرفة
        [HttpPost]
        public async Task<IActionResult> Create([FromForm] RoomCreateDto dto)
        {
            string imagePath = await SaveImage(dto.Image);

            var room = new Room
            {
                Name = dto.Name,
                RoomTypeId = dto.RoomTypeId,
                ImageUrl = imagePath,
                IsAvailable = true
            };

            var created = await _roomRepository.CreateRoomAsync(room);
            var roomWithType = await _roomRepository.GetRoomByIdAsync(created.Id);

            return Ok(new RoomDto
            {
                Id = created.Id,
                Name = created.Name,
                RoomType = roomWithType?.RoomType?.TypeName,
                IsAvailable = created.IsAvailable,
                ImageUrl = GetFullImageUrl(created.ImageUrl),
                Bookings = new List<BookingDateDto>()
            });
        }

        // ✅ تعديل غرفة
        [HttpPut]
        public async Task<IActionResult> Update([FromForm] RoomUpdateDto dto)
        {
            var room = await _roomRepository.GetRoomByIdAsync(dto.Id);
            if (room == null) return NotFound();

            room.Name = dto.Name;
            room.RoomTypeId = dto.RoomTypeId;
            room.IsAvailable = dto.IsAvailable;

            if (dto.Image != null)
                room.ImageUrl = await SaveImage(dto.Image);

            await _roomRepository.UpdateRoomAsync(room);

            return Ok();
        }

        // ✅ حذف غرفة
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var result = await _roomRepository.DeleteRoomAsync(id);

                if (!result)
                    return NotFound(new { message = "Room not found." });

                return Ok(new { message = "Room deleted successfully." });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message }); // في حالة وجود حجز مرتبط
            }
            catch (Exception)
            {
                return StatusCode(500, new { message = "An error occurred while deleting the room." });
            }
        }


        // ✅ حفظ الصورة على السيرفر
        private async Task<string> SaveImage(IFormFile image)
        {
            var fileName = Guid.NewGuid() + Path.GetExtension(image.FileName);
            var path = Path.Combine(_env.WebRootPath, "images", fileName);

            using var stream = new FileStream(path, FileMode.Create);
            await image.CopyToAsync(stream);

            return $"/images/{fileName}";
        }

        // ✅ توليد رابط الصورة الكامل
        private string GetFullImageUrl(string relativePath)
        {
            if (string.IsNullOrEmpty(relativePath)) return null;
            var baseUrl = $"{Request.Scheme}://{Request.Host}";
            return $"{baseUrl}{relativePath}";
        }
    }
}
