using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;

namespace SaaS3.RH.Application.Employees.Commands;

public sealed record DeleteEmployeeCommand(Guid Id) : ICommand<Result<bool>>;
