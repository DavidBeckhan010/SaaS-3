using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;

namespace SaaS3.Core.Application.Users.Commands;

public sealed record DeleteUserCommand(Guid Id) : ICommand<Result<bool>>;
