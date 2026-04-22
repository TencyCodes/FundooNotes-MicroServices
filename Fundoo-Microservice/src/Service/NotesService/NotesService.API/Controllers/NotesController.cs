using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using NotesService.Application.DTOs;
using NotesService.Application.Features.Notes.Commands;
using NotesService.Application.Features.Notes.Queries;

namespace NotesService.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize] // Protect all endpoints with JWT
public class NotesController : ControllerBase
{
    private readonly IMediator _mediator;

    public NotesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // -------------------------------
    // Helper: Extract UserId from JWT
    // -------------------------------
    private Guid GetUserId()
    {
        // JWT claim "sub" contains userId (we set this in UserService)
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub");

        if (userId == null)
            throw new Exception("UserId not found in token");

        return Guid.Parse(userId);
    }

    // -------------------------------
    // CREATE NOTE
    // -------------------------------
    [HttpPost]
    public async Task<IActionResult> Create(CreateNoteDto dto)
    {
        var userId = GetUserId();

        var noteId = await _mediator.Send(
            new CreateNoteCommand(userId, dto));

        return Ok(new { noteId });
    }

    // -------------------------------
    // GET USER NOTES
    // -------------------------------
    [HttpGet]
    public async Task<IActionResult> GetUserNotes()
    {
        var userId = GetUserId();

        var notes = await _mediator.Send(
            new GetUserNotesQuery(userId));

        return Ok(notes);
    }

    // -------------------------------
    // UPDATE NOTE
    // -------------------------------
    [HttpPut]
    public async Task<IActionResult> Update(UpdateNoteDto dto)
    {
        var userId = GetUserId();

        await _mediator.Send(
            new UpdateNoteCommand(userId, dto));

        return Ok();
    }
}