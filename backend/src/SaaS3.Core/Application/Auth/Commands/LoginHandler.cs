using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Core.Application.Auth.Common;
using SaaS3.Core.Infrastructure.Auth;
using SaaS3.Core.Persistence;

namespace SaaS3.Core.Application.Auth.Commands;

public sealed class LoginHandler : ICommandHandler<LoginCommand, Result<AuthResponse>>
{
    private readonly CoreDbContext _context;
    private readonly JwtProvider _jwtProvider;
    private readonly PasswordHasher _passwordHasher;

    public LoginHandler(CoreDbContext context, JwtProvider jwtProvider, PasswordHasher passwordHasher)
    {
        _context = context;
        _jwtProvider = jwtProvider;
        _passwordHasher = passwordHasher;
    }

    public async Task<Result<AuthResponse>> Handle(LoginCommand request, CancellationToken ct)
    {
        var user = await _context.Users
            .Include(u => u.Role)
                .ThenInclude(r => r!.RolePermissions)
            .FirstOrDefaultAsync(u => u.Email == request.Email, ct);

        if (user is null)
            return Result<AuthResponse>.Failure(Error.Unauthorized("Invalid credentials"));

        if (!_passwordHasher.Verify(request.Password, user.PasswordHash))
            return Result<AuthResponse>.Failure(Error.Unauthorized("Invalid credentials"));

        if (!user.IsActive)
            return Result<AuthResponse>.Failure(Error.Unauthorized("User is inactive"));

        user.LastLoginAt = DateTime.UtcNow;
        await _context.SaveChangesAsync(ct);

        var permissions = user.UserPermissions
            .Select(up => up.Permission)
            .Concat(user.Role?.RolePermissions.Select(rp => rp.Permission) ?? [])
            .Distinct()
            .ToList();

        var token = _jwtProvider.GenerateToken(user, permissions);

        TenantInfo? tenantInfo = null;
        if (user.TenantId.HasValue)
        {
            var tenant = await _context.Tenants.FindAsync(new object[] { user.TenantId.Value }, ct);
            if (tenant is not null)
                tenantInfo = new TenantInfo(tenant.Id, tenant.Name, tenant.Slug);
        }

        return Result<AuthResponse>.Success(new AuthResponse(
            token.AccessToken,
            token.RefreshToken,
            token.ExpiresAt,
            new UserInfo(user.Id, user.Name, user.Email, user.Role?.Name ?? ""),
            tenantInfo));
    }
}
