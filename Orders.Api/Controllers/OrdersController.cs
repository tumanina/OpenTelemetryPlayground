using Microsoft.AspNetCore.Mvc;
using Orders.Api.Models;
using Orders.Api.Services;

namespace Orders.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class OrdersController(IOrderService service) : ControllerBase
    {
        private readonly IOrderService _orderService = service;

        [HttpPost(Name = "CreateOrder")]
        public async Task<IActionResult> CreateOrder(Order order)
        {
            var result = await _orderService.CreateOrder(order);
            return result ? Ok() : BadRequest();
        }
    }
}
