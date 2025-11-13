using Microsoft.AspNetCore.Identity;

namespace WebHotalApi.Model
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; }

        // علاقته بالحجوزات
        public ICollection<Booking> Bookings { get; set; }
    }
}
