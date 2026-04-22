using CollaborationService.Application.DTOs;
using CollaborationService.Application.Features.Collaborations.Commands;
using CollaborationService.Application.Features.Collaborations.Handlers;
using CollaborationService.Application.Interfaces;
using CollaborationService.Domain.Entities;
using CollaborationService.Domain.Enums;

namespace CollaborationService.Tests;

[TestClass]
public class AddCollaboratorHandlerTests
{
    [TestMethod]
    public async Task Should_Add_Collaborator_When_Not_Duplicate()
    {
        var repo = new FakeCollaborationRepo();
        var handler = new AddCollaboratorCommandHandler(repo);

        var command = new AddCollaboratorCommand(
            Guid.NewGuid(),
            Guid.NewGuid(),
            new AddCollaboratorDto(Guid.NewGuid(), CollaborationPermission.Viewer));

        var result = await handler.Handle(command, default);

        Assert.AreNotEqual(Guid.Empty, result);
    }

    [TestMethod]
    public async Task Should_Throw_When_Duplicate_Collaborator_Exists()
    {
        var noteId = Guid.NewGuid();
        var ownerUserId = Guid.NewGuid();
        var collaboratorId = Guid.NewGuid();

        var repo = new FakeCollaborationRepo();
        await repo.AddAsync(new Collaboration(noteId, ownerUserId, collaboratorId, CollaborationPermission.Viewer));

        var handler = new AddCollaboratorCommandHandler(repo);
        var command = new AddCollaboratorCommand(
            noteId,
            ownerUserId,
            new AddCollaboratorDto(collaboratorId, CollaborationPermission.Viewer));

        await Assert.ThrowsExceptionAsync<Exception>(() => handler.Handle(command, default));
    }
}

class FakeCollaborationRepo : ICollaborationRepository
{
    private readonly List<Collaboration> _items = new();

    public Task<Collaboration?> GetByNoteAndCollaboratorAsync(Guid noteId, Guid ownerUserId, Guid collaboratorUserId)
    {
        var item = _items.FirstOrDefault(x =>
            x.NoteId == noteId &&
            x.OwnerUserId == ownerUserId &&
            x.CollaboratorUserId == collaboratorUserId);

        return Task.FromResult(item);
    }

    public Task<List<Collaboration>> GetByNoteIdAsync(Guid noteId, Guid ownerUserId)
    {
        return Task.FromResult(
            _items.Where(x => x.NoteId == noteId && x.OwnerUserId == ownerUserId).ToList());
    }

    public Task AddAsync(Collaboration collaboration)
    {
        _items.Add(collaboration);
        return Task.CompletedTask;
    }

    public Task<bool> RemoveAsync(Guid noteId, Guid ownerUserId, Guid collaboratorUserId)
    {
        var item = _items.FirstOrDefault(x =>
            x.NoteId == noteId &&
            x.OwnerUserId == ownerUserId &&
            x.CollaboratorUserId == collaboratorUserId);

        if (item is null)
            return Task.FromResult(false);

        _items.Remove(item);
        return Task.FromResult(true);
    }
}
