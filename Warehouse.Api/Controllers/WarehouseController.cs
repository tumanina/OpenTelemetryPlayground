using Microsoft.AspNetCore.Mvc;

namespace Warehouse.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WarehouseController : ControllerBase
    {
        [HttpPost(Name = "PlaceOrder")]
        public IActionResult PlaceOrder(Item item)
        {
            if (item.Sku == "123")
            {
                return BadRequest($"Place order failed with reason: Not enough sku '{item.Sku}'");
            }
            else
            {
                return Ok();
            }
        }
    }

    public record Item(string Sku, short Count);
}
