namespace EcommerceApi.Domain.Entities;

public enum OrderStatus
{
    Pending = 1,
    Reserved = 2,
    Paid = 3, 
    Cancelled = 4
}

public class Order
{
    public Guid Id { get; private set; }
    public Guid CustomerId { get; private set; }
    public OrderStatus Status { get; private set; }
    public decimal TotalAmount { get; private set; }
    public string IdempotencyKey { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }

    private readonly List<OrderItem> _items = new();
    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

    private Order() {}

    public static Order Create(Guid customerId, string idempotencyKey)
    {
        return new Order
        {
            Id = Guid.NewGuid(),
            CustomerId = customerId,
            Status = OrderStatus.Reserved,
            IdempotencyKey = idempotencyKey,
            CreatedAt = DateTime.UtcNow, 
            TotalAmount = 0m
        };
    }

    public void AddItem(Product product, int quantity)
    {
        var item = new OrderItem(Id, product.Id, quantity, product.Price);
        _items.Add(item);
        TotalAmount += item.Quantity * item.UnitPrice;
    }
}

public class OrderItem
{
    public Guid Id { get; private set; }
    public Guid OrderId { get; private set; }
    public Guid ProductId { get; private set; }
    public int Quantity { get; private set; }
    public decimal UnitPrice { get; private set; }

    private OrderItem() {}

    internal OrderItem(Guid orderId, Guid productId, int quantity, decimal unitPrice)
    {
        Id = Guid.NewGuid();
        OrderId = orderId;
        ProductId = productId;
        Quantity = quantity;
        UnitPrice = unitPrice;
    }
}