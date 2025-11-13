using Microsoft.EntityFrameworkCore;
using WebHotalApi.Data;
using WebHotalApi.DTOs;
using WebHotalApi.Model;

namespace WebHotalApi.Services
{
    public class RoomRepository : IRoomRepository
    {
        private readonly ApplicationDbContext _context;

        public RoomRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResult<Room>> SearchRoomsAsync(RoomSearchDto dto)
        {
            var query = _context.Rooms
                .Include(r => r.RoomType)
                .Include(r => r.Bookings)
                .Where(r => r.IsAvailable)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(dto.Name))
                query = query.Where(r => r.Name.Contains(dto.Name));

            if (dto.RoomTypeId.HasValue)
                query = query.Where(r => r.RoomTypeId == dto.RoomTypeId.Value);

            var totalCount = await query.CountAsync();

            // ✅ لو PageSize = 0 → رجّع كل النتائج (يعني من غير Paging)
            if (dto.PageSize == 0)
            {
                var allItems = await query.ToListAsync();
                return new PagedResult<Room>
                {
                    Items = allItems,
                    TotalCount = totalCount
                };
            }

            // ✅ تأمين القيم الافتراضية
            var page = dto.Page.HasValue && dto.Page > 0 ? dto.Page.Value : 1;
            var pageSize = dto.PageSize.HasValue && dto.PageSize > 0 ? dto.PageSize.Value : 10;

            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<Room>
            {
                Items = items,
                TotalCount = totalCount
            };
        }



        public async Task<IEnumerable<RoomType>> GetRoomTypesAsync()
            => await _context.RoomTypes.ToListAsync();

        public async Task<Room> CreateRoomAsync(Room room)
        {
            _context.Rooms.Add(room);
            await _context.SaveChangesAsync();
            return room;
        }

        public async Task<Room> UpdateRoomAsync(Room room)
        {
            _context.Rooms.Update(room);
            await _context.SaveChangesAsync();
            return room;
        }

        public async Task<IEnumerable<Room>> GetAllRoomsAsync()
        {
            return await _context.Rooms
                .Include(r => r.RoomType)
                .Include(r => r.Bookings) // ✅ Include bookings
                .ToListAsync();
        }

        public async Task<bool> DeleteRoomAsync(int id)
        {
            var room = await _context.Rooms.FindAsync(id);

            if (room == null)
                return false;

            bool hasBookings = await _context.Bookings.AnyAsync(b => b.RoomId == id);
            if (hasBookings)
                throw new InvalidOperationException("Cannot delete room with existing bookings.");

            _context.Rooms.Remove(room);
            await _context.SaveChangesAsync();
            return true;
        }





        public async Task<Room> GetRoomByIdAsync(int id)
        {
            return await _context.Rooms
                .Include(r => r.RoomType)
                .Include(r => r.Bookings) // ✅ Include bookings
                .FirstOrDefaultAsync(r => r.Id == id);
        }
    }
}
