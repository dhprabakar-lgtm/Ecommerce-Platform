using Microsoft.Extensions.Logging;

namespace EventBus;

/// <summary>
/// In-memory event bus for local development. Replace with Azure Service Bus in production.
/// </summary>
public class InMemoryEventBus : IEventBus
{
    private readonly ILogger<InMemoryEventBus> _logger;

    public InMemoryEventBus(ILogger<InMemoryEventBus> logger)
    {
        _logger = logger;
    }

    public Task PublishAsync<T>(T @event, CancellationToken cancellationToken = default) where T : IntegrationEvent
    {
        _logger.LogInformation(
            "[EventBus] Published event {EventType} with Id {EventId}",
            @event.EventType, @event.EventId);
        return Task.CompletedTask;
    }

    public Task SubscribeAsync<T>(Func<T, Task> handler, CancellationToken cancellationToken = default) where T : IntegrationEvent
    {
        _logger.LogInformation("[EventBus] Subscribed to event {EventType}", typeof(T).Name);
        return Task.CompletedTask;
    }
}
