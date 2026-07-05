namespace PrivateSetProperty.Domain;

public sealed class Order
{
    private readonly List<OrderLine> _lines = [];

    private Order()
    {
    }

    public Order(Guid customerId)
    {
        if (customerId == Guid.Empty)
        {
            throw new ArgumentException("Customer id is required.", nameof(customerId));
        }

        Id = Guid.NewGuid();
        CustomerId = customerId;
        Status = OrderStatus.Draft;
        CreatedAtUtc = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid CustomerId { get; private set; }

    public OrderStatus Status { get; private set; }

    public DateTimeOffset CreatedAtUtc { get; private set; }

    public DateTimeOffset? SubmittedAtUtc { get; private set; }

    public DateTimeOffset? PaidAtUtc { get; private set; }

    public IReadOnlyCollection<OrderLine> Lines => _lines.AsReadOnly();

    public decimal TotalAmount => _lines.Sum(line => line.LineTotal);

    public void AddLine(string productName, int quantity, decimal unitPrice)
    {
        EnsureDraft("Only draft orders can be changed.");
        _lines.Add(new OrderLine(productName, quantity, unitPrice));
    }

    public void Submit()
    {
        EnsureDraft("Only draft orders can be submitted.");

        if (_lines.Count == 0)
        {
            throw new InvalidOperationException("Cannot submit an order without lines.");
        }

        Status = OrderStatus.Submitted;
        SubmittedAtUtc = DateTimeOffset.UtcNow;
    }

    public void MarkAsPaid()
    {
        if (Status != OrderStatus.Submitted)
        {
            throw new InvalidOperationException("Only submitted orders can be marked as paid.");
        }

        Status = OrderStatus.Paid;
        PaidAtUtc = DateTimeOffset.UtcNow;
    }

    public void Cancel(string reason)
    {
        if (string.IsNullOrWhiteSpace(reason))
        {
            throw new ArgumentException("Cancellation reason is required.", nameof(reason));
        }

        if (Status == OrderStatus.Paid)
        {
            throw new InvalidOperationException("A paid order cannot be cancelled.");
        }

        Status = OrderStatus.Cancelled;
    }

    private void EnsureDraft(string message)
    {
        if (Status != OrderStatus.Draft)
        {
            throw new InvalidOperationException(message);
        }
    }
}
