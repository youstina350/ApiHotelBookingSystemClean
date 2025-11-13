using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebHotalApi.Controllers
{
    [ApiController]
    [Route("api/booking")]
    [Authorize]
    public class BookingController : ControllerBase
    {
        [HttpPost]
        public IActionResult BookRoom()
        {
            return BadRequest("Direct booking is disabled. Please complete the payment process via Stripe.");
        }
    }
}
