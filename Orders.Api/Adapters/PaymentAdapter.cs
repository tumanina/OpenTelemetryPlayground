using Orders.Api.Models;

namespace Orders.Api.Adapters
{
    public class PaymentAdapter : IPaymentAdapter
    {
        public async Task<bool> MakePayment(Payment payment)
        {
            using var httpClient = new HttpClient();

            var response = await httpClient.PostAsJsonAsync($"https://localhost:7223/payment", payment);

            return response.IsSuccessStatusCode;
        }
    }
}
