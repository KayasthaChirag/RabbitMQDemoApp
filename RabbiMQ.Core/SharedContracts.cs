namespace RabbiMQ.Core;

public class SharedContracts
{
    // Records are great for messaging because they are immutable by default.
    public record SubmitOrder(Guid OrderId, string CustomerName, decimal Amount, DateTime Timestamp);
}
