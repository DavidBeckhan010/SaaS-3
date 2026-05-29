using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Core.Persistence;

namespace SaaS3.Core.Application.Users.Commands;

public sealed class DeleteUserHandler : ICommandHandler<DeleteUserCommand, Result<bool>>
{
    private readonly CoreDbContext _context;

    public DeleteUserHandler(CoreDbContext context)
    {
        _context = context;
    }

    public async Task<Result<bool>> Handle(DeleteUserCommand request, CancellationToken ct)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == request.Id, ct);

        if (user is null)
            return Result<bool>.Failure(Error.NotFound("User"));

        _context.Users.Remove(user);
        await _context.SaveChangesAsync(ct);

        return Result<bool>.Success(true);
    }
}
