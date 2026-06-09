namespace Orders.Api.Models
{
    public record Payment(Guid UserId, decimal Amount);
}
