using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WebHotalApi.DTOs;
using WebHotalApi.Services;

namespace WebHotalApi.Controllers
{
    [ApiController]
    [Route("api/stripe")]
    [Authorize]
    public class StripeController : ControllerBase
    {
        private readonly IStripeService _stripeService;

        public StripeController(IStripeService stripeService)
        {
            _stripeService = stripeService;
        }

        [HttpPost("create-session")]
        public async Task<IActionResult> CreateSession([FromBody] StripeSessionDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            try
            {
                var result = await _stripeService.CreatePaymentSessionAsync(dto, userId);
                return Ok(new
                {
                    paymentUrl = result.Url,
                    sessionId = result.SessionId
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [AllowAnonymous]
        [HttpPost("webhook")]
        public async Task<IActionResult> StripeWebhook()
        {
            var json = await new StreamReader(Request.Body).ReadToEndAsync();
            var signature = Request.Headers["Stripe-Signature"];

            await _stripeService.HandleStripeWebhookAsync(json, signature);
            return Ok();
        }
    }
}
