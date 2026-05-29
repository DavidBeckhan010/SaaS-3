using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Core.Application.Auth.Common;
using SaaS3.Core.Domain.Entities;
using SaaS3.Core.Infrastructure.Auth;
using SaaS3.Core.Persistence;

namespace SaaS3.Core.Application.Auth.Commands;

public sealed class RegisterHandler : ICommandHandler<RegisterCommand, Result<AuthResponse>>
{
    private readonly CoreDbContext _context;
    private readonly JwtProvider _jwtProvider;
    private readonly PasswordHasher _passwordHasher;

    public RegisterHandler(CoreDbContext context, JwtProvider jwtProvider, PasswordHasher passwordHasher)
    {
        _context = context;
        _jwtProvider = jwtProvider;
        _passwordHasher = passwordHasher;
    }

    public async Task<Result<AuthResponse>> Handle(RegisterCommand request, CancellationToken ct)
    {
        var existing = await _context.Users.AnyAsync(u => u.Email == request.Email, ct);
        if (existing)
            return Result<AuthResponse>.Failure(Error.Conflict("Email already registered"));

        var user = new User
        {
            Name = request.Name,
            Email = request.Email,
            PasswordHash = _passwordHasher.Hash(request.Password),
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync(ct);

        var token = _jwtProvider.GenerateToken(user, []);

        return Result<AuthResponse>.Success(new AuthResponse(
            token.AccessToken,
            token.RefreshToken,
            token.ExpiresAt,
            new UserInfo(user.Id, user.Name, user.Email, ""),
            null));
    }
}
