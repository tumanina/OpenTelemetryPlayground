using Orders.Api.Models;

namespace Orders.Api.Services
{
    public interface IOrderService
    {
        public Task<bool> CreateOrder(Order order);
    }
}
