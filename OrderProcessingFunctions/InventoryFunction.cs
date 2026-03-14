using System;
using System.Threading.Tasks;
using Azure.Messaging.ServiceBus;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace OrderProcessingFunctions;

public class InventoryFunction
{
    private readonly ILogger<InventoryFunction> _logger;

    public InventoryFunction(ILogger<InventoryFunction> logger)
    {
        _logger = logger;
    }

    [Function(nameof(InventoryFunction))]
    public async Task Run(
        [ServiceBusTrigger("orders", "inventory-service", Connection = "ServiceBusConnection")]
        ServiceBusReceivedMessage message,
        ServiceBusMessageActions messageActions)
    {
        _logger.LogInformation("Message ID: {id}", message.MessageId);
        _logger.LogInformation("Message Body: {body}", message.Body);
        _logger.LogInformation("Message Content-Type: {contentType}", message.ContentType);

            // Complete the message
        await messageActions.CompleteMessageAsync(message);
    }
}