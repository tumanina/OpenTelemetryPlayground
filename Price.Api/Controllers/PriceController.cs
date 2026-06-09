using Microsoft.AspNetCore.Mvc;

namespace Price.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PriceController : ControllerBase
    {
        [HttpGet(Name = "GetPrice")]
        public IActionResult GetPrice(string sku)
        {
            if (sku == "124")
            {
                return NotFound($"Item with sku '{sku}' not found");
            }
            else
            {
                return Ok(15);
            }
        }
    }

    public record Price(string Sku);
}
