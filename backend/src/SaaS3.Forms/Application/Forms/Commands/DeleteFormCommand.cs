using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Forms.Persistence;

namespace SaaS3.Forms.Application.Forms.Commands;

public sealed record DeleteFormCommand(Guid Id) : ICommand<Result<bool>>;

public sealed class DeleteFormHandler : IRequestHandler<DeleteFormCommand, Result<bool>>
{
    private readonly FormsDbContext _context;

    public DeleteFormHandler(FormsDbContext context) => _context = context;

    public async Task<Result<bool>> Handle(DeleteFormCommand request, CancellationToken ct)
    {
        var form = await _context.Forms.FirstOrDefaultAsync(f => f.Id == request.Id, ct);
        if (form is null)
            return Result<bool>.Failure(Error.NotFound("Form"));

        _context.Forms.Remove(form);
        await _context.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }
}
