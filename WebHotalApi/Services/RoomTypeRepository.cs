using Microsoft.EntityFrameworkCore;
using WebHotalApi.Data;
using WebHotalApi.Model;

namespace WebHotalApi.Services
{
    public class RoomTypeRepository : IRoomTypeRepository
    {
        private readonly ApplicationDbContext _context;

        public RoomTypeRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<RoomType>> GetAllAsync()
            => await _context.RoomTypes.ToListAsync();

        public async Task<RoomType> GetByIdAsync(int id)
            => await _context.RoomTypes.FindAsync(id);

        public async Task<RoomType> CreateAsync(RoomType roomType)
        {
            _context.RoomTypes.Add(roomType);
            await _context.SaveChangesAsync();
            return roomType;
        }

        public async Task<RoomType> UpdateAsync(RoomType roomType)
        {
            _context.RoomTypes.Update(roomType);
            await _context.SaveChangesAsync();
            return roomType;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var type = await _context.RoomTypes.FindAsync(id);
            if (type == null) return false;

            _context.RoomTypes.Remove(type);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
