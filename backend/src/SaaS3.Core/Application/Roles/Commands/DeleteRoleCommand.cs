using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;

namespace SaaS3.Core.Application.Roles.Commands;

public sealed record DeleteRoleCommand(Guid Id) : ICommand<Result<bool>>;
