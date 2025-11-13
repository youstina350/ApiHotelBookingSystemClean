using Microsoft.EntityFrameworkCore;
using WebHotalApi.Data;
using WebHotalApi.Model;

namespace WebHotalApi.Services
{
    public class BookingRepository : IBookingRepository
    {
        private readonly ApplicationDbContext _context;

        public BookingRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> CreateBookingAsync(Booking booking)
        {
            // ✅ تحميل الغرفة مع نوعها
            var room = await _context.Rooms
                .Include(r => r.RoomType)
                .Include(r => r.Bookings)
                .FirstOrDefaultAsync(r => r.Id == booking.RoomId);

            if (room == null || room.RoomType == null)
                return false;

            // ✅ التحقق من أن الغرفة متاحة في الفترة المطلوبة (لا يوجد حجز متداخل)
            bool isOverlapping = room.Bookings.Any(b =>
                (booking.CheckInDate < b.CheckOutDate) &&
                (booking.CheckOutDate > b.CheckInDate)
            );

            if (isOverlapping)
                return false;

            // ✅ إذا لم يكن هناك تعارض، أضف الحجز
            _context.Bookings.Add(booking);

            // ✅ لا نغير حالة IsAvailable إلا لو أردنا عرض الحجز الحالي فقط
            // ولو عايز تعكس availability حسب التاريخ ممكن تعمله في الواجهة بس

            await _context.SaveChangesAsync();
            return true;
        }
    }
}
