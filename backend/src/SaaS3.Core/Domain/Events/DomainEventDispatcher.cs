using MediatR;
using SaaS3.BuildingBlocks.Domain;

namespace SaaS3.Core.Domain.Events;

public static class DomainEventDispatcher
{
    public static async Task DispatchAsync(IPublisher publisher, IReadOnlyCollection<IDomainEvent> events, CancellationToken ct = default)
    {
        foreach (var domainEvent in events)
        {
            await publisher.Publish(domainEvent, ct);
        }
    }
}
