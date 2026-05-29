using MediatR;

namespace SaaS3.BuildingBlocks.Domain;

public interface IDomainEvent : INotification
{
    DateTime OccurredAt { get; }
}
