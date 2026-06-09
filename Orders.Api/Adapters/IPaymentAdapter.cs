using Orders.Api.Models;

namespace Orders.Api.Adapters
{
    public interface IPaymentAdapter
    {
        public Task<bool> MakePayment(Payment payment);
    }
}
