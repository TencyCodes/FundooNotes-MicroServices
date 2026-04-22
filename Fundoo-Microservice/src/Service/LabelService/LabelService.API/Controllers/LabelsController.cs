using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

using LabelService.Application.DTOs;
using LabelService.Application.Features.Labels.Commands;
using LabelService.Application.Features.Labels.Queries;

namespace LabelService.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize] // All endpoints require valid JWT
public class LabelsController : ControllerBase
{
    private readonly IMediator _mediator;

    public LabelsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // -------------------------------
    // Extract UserId from JWT
    // -------------------------------
    private Guid GetUserId()
    {
        // JWT "sub" claim contains userId (set in Auth/User service)
        var userId = User.FindFirstValue("sub");

        if (userId == null)
            throw new Exception("UserId missing in token");

        return Guid.Parse(userId);
    }

    // -------------------------------
    // CREATE LABEL
    // -------------------------------
    [HttpPost]
    public async Task<IActionResult> Create(CreateLabelDto dto)
    {
        var userId = GetUserId();

        var labelId = await _mediator.Send(
            new CreateLabelCommand(userId, dto));

        return Ok(new { labelId });
    }

    // -------------------------------
    // RENAME LABEL
    // -------------------------------
    [HttpPut]
    public async Task<IActionResult> Rename(RenameLabelDto dto)
    {
        var userId = GetUserId();

        await _mediator.Send(
            new RenameLabelCommand(userId, dto));

        return Ok();
    }

    // -------------------------------
    // ADD LABEL TO NOTE
    // -------------------------------
    [HttpPost("assign")]
    public async Task<IActionResult> AddLabelToNote(AddLabelToNoteDto dto)
    {
        var userId = GetUserId();

        await _mediator.Send(
            new AddLabelToNoteCommand(userId, dto));

        return Ok();
    }

    // -------------------------------
    // GET ALL LABELS
    // -------------------------------
    [HttpGet]
    public async Task<IActionResult> GetLabels()
    {
        var userId = GetUserId();

        var result = await _mediator.Send(
            new GetLabelQuery(userId));

        return Ok(result);
    }

    // -------------------------------
    // GET LABELS FOR NOTE
    // -------------------------------
    [HttpGet("note/{noteId}")]
    public async Task<IActionResult> GetLabelsForNote(Guid noteId)
    {
        var userId = GetUserId();

        var result = await _mediator.Send(
            new GetLabelsForNoteQuery(userId, noteId));

        return Ok(result);
    }
}