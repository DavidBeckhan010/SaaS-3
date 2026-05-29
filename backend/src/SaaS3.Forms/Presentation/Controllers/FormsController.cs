using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Forms.Application.Forms.Commands;
using SaaS3.Forms.Application.Forms.Queries;
using SaaS3.Forms.Presentation.DTOs;

namespace SaaS3.Forms.Presentation.Controllers;

[ApiController]
[Route("api/forms")]
[Authorize]
public class FormsController : ControllerBase
{
    private readonly IMediator _mediator;

    public FormsController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<ActionResult<Result<List<FormListItem>>>> GetAll([FromQuery] string? module)
    {
        var result = await _mediator.Send(new GetFormsQuery(module));
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Result<FormDetailResponse>>> GetById(Guid id)
    {
        var result = await _mediator.Send(new GetFormByIdQuery(id));
        return result.IsSuccess ? Ok(result) : NotFound(result);
    }

    [HttpPost]
    public async Task<ActionResult<Result<FormResponse>>> Create([FromBody] CreateFormRequest request)
    {
        var result = await _mediator.Send(new CreateFormCommand(
            request.Name, request.Description, request.Module, request.RequiresAuth));
        return CreatedAtAction(nameof(GetById), new { id = result.Value?.Id }, result);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<Result<FormResponse>>> Update(Guid id, [FromBody] UpdateFormRequest request)
    {
        var result = await _mediator.Send(new UpdateFormCommand(id, request.Name, request.Description));
        return result.IsSuccess ? Ok(result) : NotFound(result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<Result<bool>>> Delete(Guid id)
    {
        var result = await _mediator.Send(new DeleteFormCommand(id));
        return result.IsSuccess ? Ok(result) : NotFound(result);
    }

    [HttpPost("{id:guid}/publish")]
    public async Task<ActionResult<Result<FormResponse>>> Publish(Guid id)
    {
        var result = await _mediator.Send(new PublishFormCommand(id));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPut("{id:guid}/schema")]
    public async Task<ActionResult<Result<bool>>> SaveSchema(Guid id, [FromBody] SaveSchemaRequest request)
    {
        var result = await _mediator.Send(new SaveSchemaCommand(id, request.SchemaJson));
        return result.IsSuccess ? Ok(result) : NotFound(result);
    }
}
