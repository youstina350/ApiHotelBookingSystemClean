using Stripe.Checkout;
using WebHotalApi.Data;
using WebHotalApi.DTOs;
using WebHotalApi.Model;
using Microsoft.EntityFrameworkCore;

namespace WebHotalApi.Services
{
    public class StripeService : IStripeService
    {
        private readonly IConfiguration _config;
        private readonly ApplicationDbContext _context;

        public StripeService(IConfiguration config, ApplicationDbContext context)
        {
            _config = config;
            _context = context;
            Stripe.StripeConfiguration.ApiKey = _config["Stripe:SecretKey"];
        }

        public async Task<(string Url, string SessionId)> CreatePaymentSessionAsync(StripeSessionDto dto, string userId)
        {
            var room = await _context.Rooms.Include(r => r.RoomType).FirstOrDefaultAsync(r => r.Id == dto.RoomId);
            if (room == null)
                throw new Exception("Room not found");

            // Check if room is already booked
            bool isConflict = await _context.Bookings.AnyAsync(b =>
                b.RoomId == dto.RoomId &&
                (
                    (dto.CheckInDate >= b.CheckInDate && dto.CheckInDate < b.CheckOutDate) ||
                    (dto.CheckOutDate > b.CheckInDate && dto.CheckOutDate <= b.CheckOutDate) ||
                    (dto.CheckInDate <= b.CheckInDate && dto.CheckOutDate >= b.CheckOutDate)
                )
            );

            if (isConflict)
                throw new Exception("Room is already booked for the selected dates");

            // حساب عدد الليالي والسعر
            var nights = (dto.CheckOutDate - dto.CheckInDate).Days;
            if (nights <= 0) nights = 1;
            var pricePerNight = room.RoomType.PricePerNight;
            var totalPrice = pricePerNight * nights;

            // ✅ استخدام الرابط من appsettings
            var baseSuccessUrl = _config["Stripe:SuccessUrl"];
            var successUrl = $"{baseSuccessUrl}" +
                             $"&roomName={Uri.EscapeDataString(room.Name)}" +
                             $"&checkIn={dto.CheckInDate:yyyy-MM-dd}" +
                             $"&checkOut={dto.CheckOutDate:yyyy-MM-dd}" +
                             $"&price={totalPrice}";

            var options = new SessionCreateOptions
            {
                PaymentMethodTypes = new List<string> { "card" },
                LineItems = new List<SessionLineItemOptions>
        {
            new SessionLineItemOptions
            {
                PriceData = new SessionLineItemPriceDataOptions
                {
                    Currency = "usd",
                    UnitAmountDecimal = pricePerNight * 100,
                    ProductData = new SessionLineItemPriceDataProductDataOptions
                    {
                        Name = $"{room.Name} - {room.RoomType.TypeName}"
                    }
                },
                Quantity = nights
            }
        },
                Mode = "payment",
                SuccessUrl = successUrl,
                CancelUrl = _config["Stripe:CancelUrl"],
                Metadata = new Dictionary<string, string>
        {
            { "RoomId", dto.RoomId.ToString() },
            { "CheckIn", dto.CheckInDate.ToString("yyyy-MM-dd") },
            { "CheckOut", dto.CheckOutDate.ToString("yyyy-MM-dd") },
            { "UserId", userId }
        }
            };

            var service = new SessionService();
            var session = await service.CreateAsync(options);

            return (session.Url, session.Id);
        }


        public async Task HandleStripeWebhookAsync(string json, string signature)
        {
            var secret = _config["Stripe:WebhookSecret"];
            var stripeEvent = Stripe.EventUtility.ConstructEvent(json, signature, secret);

            if (stripeEvent.Type == "checkout.session.completed")
            {
                var session = stripeEvent.Data.Object as Session;
                if (session != null && session.Metadata != null)
                {
                    int roomId = int.Parse(session.Metadata["RoomId"]);
                    DateTime checkIn = DateTime.Parse(session.Metadata["CheckIn"]);
                    DateTime checkOut = DateTime.Parse(session.Metadata["CheckOut"]);
                    string userId = session.Metadata["UserId"];

                    // ✅ تأكيد عدم وجود حجز متداخل
                    bool isConflict = await _context.Bookings
                        .AnyAsync(b =>
                            b.RoomId == roomId &&
                            (
                                (checkIn >= b.CheckInDate && checkIn < b.CheckOutDate) ||
                                (checkOut > b.CheckInDate && checkOut <= b.CheckOutDate) ||
                                (checkIn <= b.CheckInDate && checkOut >= b.CheckOutDate)
                            )
                        );

                    if (isConflict)
                        return;

                    var room = await _context.Rooms.Include(r => r.RoomType).FirstOrDefaultAsync(r => r.Id == roomId);
                    if (room == null) return;

                    room.RoomType.AvailableCount--;

                    var booking = new Booking
                    {
                        RoomId = roomId,
                        CheckInDate = checkIn,
                        CheckOutDate = checkOut,
                        IsPaid = true,
                        PaymentReference = session.PaymentIntentId,
                        UserId = userId
                    };

                    _context.Bookings.Add(booking);
                    await _context.SaveChangesAsync();
                }
            }
        }

        public async Task<bool> VerifyPaymentAsync(string sessionId)
        {
            var service = new SessionService();
            var session = await service.GetAsync(sessionId);
            return session.PaymentStatus == "paid";
        }
    }
}
