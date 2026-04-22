using System.Security.Claims;
using CollaborationService.Application.DTOs;
using CollaborationService.Application.Features.Collaborations.Commands;
using CollaborationService.Application.Features.Collaborations.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CollaborationService.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CollaborationsController : ControllerBase
{
    private readonly IMediator _mediator;

    public CollaborationsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    private Guid GetUserId()
    {
        var userId = User.FindFirstValue("sub");

        if (userId == null)
            throw new Exception("UserId missing in token");

        return Guid.Parse(userId);
    }

    [HttpPost]
    public async Task<IActionResult> Add(AddCollaboratorDto dto)
    {
        var ownerId = GetUserId();

        await _mediator.Send(new AddCollaboratorCommand(ownerId, dto));

        return Ok();
    }

    [HttpDelete]
    public async Task<IActionResult> Remove(RemoveCollaboratorDto dto)
    {
        var ownerId = GetUserId();

        await _mediator.Send(new RemoveCollaboratorCommand(ownerId, dto));

        return Ok();
    }

    [HttpPut("permission")]
    public async Task<IActionResult> ChangePermission(ChangePermissionDto dto)
    {
        var ownerId = GetUserId();

        await _mediator.Send(new ChangePermissionCommand(ownerId, dto));

        return Ok();
    }

    [HttpGet("{noteId:guid}")]
    public async Task<IActionResult> Get(Guid noteId)
    {
        var result = await _mediator.Send(new GetCollaboratorsQuery(noteId));

        return Ok(result);
    }
}
