namespace Orders.Api.Adapters
{
    public class PriceAdapter : IPriceAdapter
    {
        public async Task<decimal> GetPrice(string sku)
        {
            using var httpClient = new HttpClient();

            return await httpClient.GetFromJsonAsync<decimal>($"https://localhost:7279/price?sku={sku}");
        }
    }
}
