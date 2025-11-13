using WebHotalApi.Model;

namespace WebHotalApi.Services
{
    public interface IBookingRepository
    {
        Task<bool> CreateBookingAsync(Booking booking);
    }
}
