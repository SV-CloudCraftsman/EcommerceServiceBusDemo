using Azure.Messaging.ServiceBus;
using Shared;
using System.Text.Json;

/// <summary>
/// Producer application responsible for publishing order messages
/// to the Azure Service Bus queue.
/// 
/// This application collects order details from the user,
/// serializes the order payload into JSON format,
/// and sends the message to Azure Service Bus for asynchronous processing.
/// </summary>
internal class Program
{
    /// <summary>
    /// Entry point of the producer application.
    /// 
    /// This method:
    /// 1. Establishes connection with Azure Service Bus.
    /// 2. Collects order details from the console.
    /// 3. Creates order payload.
    /// 4. Serializes payload into JSON.
    /// 5. Sends message to Azure Service Bus queue.
    /// </summary>
    static async Task Main()
    {
        // Azure Service Bus namespace connection string
        string connectionString =
            "Service Bus Connection String Here";

        // Queue name to which order messages will be published
        string queueName = "orders-queue";

        // Creates a client connection to Azure Service Bus
        await using var client =
            new ServiceBusClient(connectionString);

        // Creates a sender for the specified queue
        ServiceBusSender sender =
            client.CreateSender(queueName);

        Console.WriteLine("========================================");
        Console.WriteLine(" Azure Service Bus Producer Started ");
        Console.WriteLine("========================================");
        Console.WriteLine();

        // Collects product information from the user
        Console.WriteLine("Enter product name:");
        string? productName = Console.ReadLine();

        // Collects quantity from the user
        Console.WriteLine("Enter quantity:");
        string? quantityInput = Console.ReadLine();

        // Converts quantity input into integer
        int quantity = int.Parse(quantityInput!);

        // Collects product price from the user
        Console.WriteLine("Enter price:");
        string? priceInput = Console.ReadLine();

        // Converts price input into decimal value
        decimal price = decimal.Parse(priceInput!);

        // Creates order object containing business data
        Order order = new()
        {
            OrderId = Guid.NewGuid(),
            ProductName = productName,
            Quantity = quantity,
            Price = price,
            CreatedAt = DateTime.UtcNow.ToLocalTime()
        };

        // Serializes order object into JSON payload
        string jsonMessage =
            JsonSerializer.Serialize(order);

        // Creates Azure Service Bus message
        ServiceBusMessage message =
            new(jsonMessage);

        // Defines message content type
        message.ContentType = "application/json";

        // Adds message subject for message categorization
        message.Subject = "NewOrder";

        // Sends message asynchronously to Azure Service Bus queue
        await sender.SendMessageAsync(message);

        Console.WriteLine();
        Console.WriteLine("========================================");
        Console.WriteLine(" ORDER SENT SUCCESSFULLY ");
        Console.WriteLine("========================================");

        // Displays generated order payload
        Console.WriteLine(jsonMessage);

        Console.WriteLine("========================================");
    }
}