using Microsoft.AspNetCore.Mvc;

namespace Payment.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PaymentController : ControllerBase
    {
        [HttpGet(Name = "MakePayment")]
        public IActionResult MakePayment(Payment payment)
        {
            if (payment.UserId == Guid.Parse("B6A54F8-168D-4E0A-8173-979726BEF62A"))
            {
                return BadRequest($"Payment failed");
            }
            else
            {
                return Ok();
            }
        }
    }

    public record Payment(Guid UserId, decimal Amount);
}
