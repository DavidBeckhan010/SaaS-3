using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;

namespace SaaS3.Core.Application.Departments.Commands;

public sealed record DeleteDepartmentCommand(Guid Id) : ICommand<Result<bool>>;
