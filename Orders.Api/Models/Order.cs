namespace Orders.Api.Models
{
    public record Order(Guid UserId, string Sku, short Count);
}
