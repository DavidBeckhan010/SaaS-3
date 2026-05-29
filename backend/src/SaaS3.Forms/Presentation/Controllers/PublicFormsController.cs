using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Forms.Application.Forms.Queries;

namespace SaaS3.Forms.Presentation.Controllers;

[ApiController]
[Route("api/public/forms")]
[AllowAnonymous]
public class PublicFormsController : ControllerBase
{
    private readonly IMediator _mediator;

    public PublicFormsController(IMediator mediator) => _mediator = mediator;

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Result<FormDetailResponse>>> GetById(Guid id)
    {
        var result = await _mediator.Send(new GetFormByIdQuery(id));
        if (!result.IsSuccess) return NotFound(result);

        if (result.Value!.Status != "Published")
            return NotFound(Result<FormDetailResponse>.Failure(Error.NotFound("Formulário não publicado")));

        return Ok(result);
    }
}
