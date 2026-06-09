namespace Orders.Api.Adapters
{
    public interface IPriceAdapter
    {
        public Task<decimal> GetPrice(string sku);
    }
}
