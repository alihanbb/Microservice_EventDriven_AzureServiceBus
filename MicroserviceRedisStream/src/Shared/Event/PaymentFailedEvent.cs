namespace Shared.Event;

public class PaymentFailedEvent
{
    public Guid OrderId { get; set; }
    public string UserId { get; set; } = default!;
    public decimal Amount { get; set; }
    public DateTime CreatedAt { get; set; }
    public string Reason { get; set; } = default!;
}
