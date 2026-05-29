using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Core.Domain.Entities;
using SaaS3.Core.Infrastructure.Auth;
using SaaS3.Core.Persistence;

namespace SaaS3.Core.Application.Users.Commands;

public sealed class CreateUserHandler : ICommandHandler<CreateUserCommand, Result<UserResponse>>
{
    private readonly CoreDbContext _context;
    private readonly PasswordHasher _passwordHasher;

    public CreateUserHandler(CoreDbContext context, PasswordHasher passwordHasher)
    {
        _context = context;
        _passwordHasher = passwordHasher;
    }

    public async Task<Result<UserResponse>> Handle(CreateUserCommand request, CancellationToken ct)
    {
        var existing = await _context.Users.AnyAsync(u => u.Email == request.Email, ct);
        if (existing)
            return Result<UserResponse>.Failure(Error.Conflict("Email already in use"));

        var user = new User
        {
            Name = request.Name,
            Email = request.Email,
            PasswordHash = _passwordHasher.Hash(request.Password),
            Phone = request.Phone,
            DepartmentId = request.DepartmentId,
            RoleId = request.RoleId,
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync(ct);

        var department = request.DepartmentId is not null
            ? await _context.Departments.FindAsync([request.DepartmentId], ct)
            : null;

        var role = request.RoleId is not null
            ? await _context.Roles.FindAsync([request.RoleId], ct)
            : null;

        return Result<UserResponse>.Success(new UserResponse(
            user.Id, user.Name, user.Email, user.IsActive,
            department?.Name, role?.Name, user.CreatedAt));
    }
}
