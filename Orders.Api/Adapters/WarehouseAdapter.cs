using Orders.Api.Models;

namespace Orders.Api.Adapters
{
    public class WarehouseAdapter : IWarehouseAdapter
    {
        public async Task<bool> ReserveItem(Item item)
        {
            using var httpClient = new HttpClient();

            var response = await httpClient.PostAsJsonAsync($"https://localhost:7222/warehouse", item);

            return response.IsSuccessStatusCode;
        }
    }
}
