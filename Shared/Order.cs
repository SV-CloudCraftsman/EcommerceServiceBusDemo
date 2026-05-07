namespace Shared;

/// <summary>
/// Represents an order entity used for message communication
/// between producer and consumer applications.
/// 
/// This model acts as the message payload that is serialized
/// and transferred through Azure Service Bus.
/// </summary>
public class Order
{
    /// <summary>
    /// Gets or sets the unique identifier of the order.
    /// 
    /// This value is generated when the order is created
    /// and is used for tracking and correlation purposes.
    /// </summary>
    public Guid OrderId { get; set; }

    /// <summary>
    /// Gets or sets the name of the product associated with the order.
    /// </summary>
    public string ProductName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the quantity of the product ordered.
    /// </summary>
    public int Quantity { get; set; }

    /// <summary>
    /// Gets or sets the price of the product.
    /// 
    /// This value represents the unit price entered during order creation.
    /// </summary>
    public decimal Price { get; set; }

    /// <summary>
    /// Gets or sets the date and time when the order was created.
    /// </summary>
    public DateTime CreatedAt { get; set; }
}