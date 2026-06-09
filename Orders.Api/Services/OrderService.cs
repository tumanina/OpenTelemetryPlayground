using Orders.Api.Adapters;
using Orders.Api.Models;

namespace Orders.Api.Services
{
    public class OrderService(IPaymentAdapter paymentAdapter, IWarehouseAdapter warehouseAdapter, IPriceAdapter priceAdapter) : IOrderService
    {
        private readonly IPaymentAdapter _paymentAdapter = paymentAdapter;
        private readonly IWarehouseAdapter _warehouseAdapter = warehouseAdapter;
        private readonly IPriceAdapter _priceAdapter = priceAdapter;

        public async Task<bool> CreateOrder(Order order)
        {
            if (!await _warehouseAdapter.ReserveItem(new Item(order.Sku, order.Count)))
            {
                return false;
            }

            var price = await _priceAdapter.GetPrice(order.Sku);
            var amount = price * order.Count;

            if (!await _paymentAdapter.MakePayment(new Payment(order.UserId, amount)))
            {
                return false;
            }

            return true;
        }
    }
}
