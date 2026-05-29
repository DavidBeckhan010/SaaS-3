using MediatR;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.RH.Domain.Entities;
using SaaS3.RH.Persistence;

namespace SaaS3.RH.Application.PreRegistration.Commands;

public sealed class CreatePreRegistrationHandler : ICommandHandler<CreatePreRegistrationCommand, Result<PreRegistrationResponse>>
{
    private readonly RHDbContext _context;

    public CreatePreRegistrationHandler(RHDbContext context) => _context = context;

    public async Task<Result<PreRegistrationResponse>> Handle(CreatePreRegistrationCommand request, CancellationToken ct)
    {
        var preReg = new Domain.Entities.PreRegistration
        {
            Name = request.Name,
            Email = request.Email,
            Document = request.Document,
            Phone = request.Phone,
            Data = request.Data,
            Source = request.Source,
        };

        _context.PreRegistrations.Add(preReg);
        await _context.SaveChangesAsync(ct);

        return Result<PreRegistrationResponse>.Success(new PreRegistrationResponse(
            preReg.Id, preReg.Name, preReg.Email,
            preReg.Status.ToString(), preReg.Source, preReg.CreatedAt));
    }
}
