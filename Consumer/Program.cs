using Azure.Messaging.ServiceBus;
using Shared;
using System.Text.Json;

/// <summary>
/// Consumer application responsible for processing messages
/// from the Azure Service Bus queue.
/// 
/// This application continuously listens for incoming order messages,
/// deserializes the payload, and simulates inventory processing.
/// </summary>
internal class Program
{
    /// <summary>
    /// Entry point of the consumer application.
    /// Initializes Azure Service Bus processor and starts listening for messages.
    /// </summary>
    static async Task Main()
    {
        // Azure Service Bus namespace connection string
        string connectionString =
            "Service Bus Connection String Here";

        // Queue name from which messages will be consumed
        string queueName = "orders-queue";

        // Creates a client connection to Azure Service Bus
        await using var client =
            new ServiceBusClient(connectionString);

        // Creates a message processor for the specified queue
        // The processor internally handles polling and concurrency management
        ServiceBusProcessor processor =
            client.CreateProcessor(queueName);

        // Registers message processing handler
        processor.ProcessMessageAsync += ProcessMessageHandler;

        // Registers global error handling callback
        processor.ProcessErrorAsync += ErrorHandler;

        // Starts background message processing
        await processor.StartProcessingAsync();

        Console.WriteLine("========================================");
        Console.WriteLine(" Azure Service Bus Consumer Started ");
        Console.WriteLine("========================================");
        Console.WriteLine();
        Console.WriteLine("Listening for incoming order messages...");
        Console.WriteLine("Press any key to stop the application.");

        // Keeps the application running until user terminates it
        Console.ReadKey();

        // Gracefully stops message processing
        await processor.StopProcessingAsync();

        Console.WriteLine();
        Console.WriteLine("Message processing stopped successfully.");
    }

    /// <summary>
    /// Handles incoming Service Bus messages.
    /// 
    /// This method:
    /// 1. Reads the message body.
    /// 2. Deserializes JSON payload into Order object.
    /// 3. Simulates order inventory processing.
    /// 4. Completes the message to remove it from the queue.
    /// </summary>
    /// <param name="args">
    /// Contains message metadata and message actions.
    /// </param>
    static async Task ProcessMessageHandler(
        ProcessMessageEventArgs args)
    {
        // Reads raw message body from Azure Service Bus
        string body =
            args.Message.Body.ToString();

        // Converts JSON payload into strongly typed Order object
        Order? order =
            JsonSerializer.Deserialize<Order>(body);

        Console.WriteLine();
        Console.WriteLine("=================================");
        Console.WriteLine(" ORDER RECEIVED ");
        Console.WriteLine("=================================");

        // Displays received order details
        Console.WriteLine($"OrderId   : {order?.OrderId}");
        Console.WriteLine($"Product   : {order?.ProductName}");
        Console.WriteLine($"Quantity  : {order?.Quantity}");
        Console.WriteLine($"Price     : {order?.Price}");
        Console.WriteLine($"CreatedAt : {order?.CreatedAt}");

        Console.WriteLine();

        // Simulates inventory processing operation
        Console.WriteLine("Processing inventory update...");

        // Simulates processing delay
        await Task.Delay(1000);

        Console.WriteLine("Inventory updated successfully.");

        // Marks the message as completed.
        // Completed messages are permanently removed from the queue.
        await args.CompleteMessageAsync(args.Message);

        Console.WriteLine("Message completed successfully.");
        Console.WriteLine("=================================");
    }

    /// <summary>
    /// Handles exceptions that occur during message processing.
    /// 
    /// This callback is automatically triggered whenever:
    /// - Message processing fails
    /// - Connection issues occur
    /// - Azure Service Bus operations throw exceptions
    /// </summary>
    /// <param name="args">
    /// Contains exception details and Service Bus context information.
    /// </param>
    static Task ErrorHandler(ProcessErrorEventArgs args)
    {
        Console.WriteLine();
        Console.WriteLine("=================================");
        Console.WriteLine(" ERROR OCCURRED ");
        Console.WriteLine("=================================");

        // Displays exception details
        Console.WriteLine($"Error Source : {args.ErrorSource}");
        Console.WriteLine($"Entity Path  : {args.EntityPath}");
        Console.WriteLine($"Namespace    : {args.FullyQualifiedNamespace}");
        Console.WriteLine($"Message      : {args.Exception.Message}");

        Console.WriteLine("=================================");

        return Task.CompletedTask;
    }
}