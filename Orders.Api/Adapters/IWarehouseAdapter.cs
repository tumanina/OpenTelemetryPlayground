using Orders.Api.Models;

namespace Orders.Api.Adapters
{
    public interface IWarehouseAdapter
    {
        public Task<bool> ReserveItem(Item item);
    }
}
