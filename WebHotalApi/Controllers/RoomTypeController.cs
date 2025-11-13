using Microsoft.AspNetCore.Mvc;
using WebHotalApi.DTOs;
using WebHotalApi.Model;
using WebHotalApi.Services;

namespace WebHotalApi.Controllers
{
    [ApiController]
    [Route("api/room-types")]
    public class RoomTypeController : ControllerBase
    {
        private readonly IRoomTypeRepository _repo;

        public RoomTypeController(IRoomTypeRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var types = await _repo.GetAllAsync();
            var result = types.Select(t => new RoomTypeDto
            {
                Id = t.Id,
                TypeName = t.TypeName,
                PricePerNight = t.PricePerNight,
                AvailableCount = t.AvailableCount
            });
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var type = await _repo.GetByIdAsync(id);
            if (type == null) return NotFound();

            return Ok(new RoomTypeDto
            {
                Id = type.Id,
                TypeName = type.TypeName,
                PricePerNight = type.PricePerNight,
                AvailableCount = type.AvailableCount
            });
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] RoomTypeCreateDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var type = new RoomType
            {
                TypeName = dto.TypeName,
                PricePerNight = dto.PricePerNight,
                AvailableCount = dto.AvailableCount
            };

            var created = await _repo.CreateAsync(type);

            return Ok(new RoomTypeDto
            {
                Id = created.Id,
                TypeName = created.TypeName,
                PricePerNight = created.PricePerNight,
                AvailableCount = created.AvailableCount
            });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] RoomTypeUpdateDto dto)
        {
            if (id != dto.Id) return BadRequest("ID mismatch");

            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return NotFound();

            existing.TypeName = dto.TypeName;
            existing.PricePerNight = dto.PricePerNight;
            existing.AvailableCount = dto.AvailableCount;

            var updated = await _repo.UpdateAsync(existing);

            return Ok(new RoomTypeDto
            {
                Id = updated.Id,
                TypeName = updated.TypeName,
                PricePerNight = updated.PricePerNight,
                AvailableCount = updated.AvailableCount
            });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _repo.DeleteAsync(id);
            return success ? Ok() : NotFound();
        }
    }
}
