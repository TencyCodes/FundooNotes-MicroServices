using CollaborationService.Application.Features.Collaborations.Commands;
using CollaborationService.Application.Features.Collaborations.Handlers;
using CollaborationService.Application.Interfaces;
using CollaborationService.Domain.Entities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CollaborationService.Tests;

[TestClass]
public class CollaborationTests
{
    [TestMethod]
    public async Task Should_Add_Collaborator()
    {
        var repo = new FakeRepo();
        var handler = new AddCollaboratorCommandHandler(repo);

        var command = new AddCollaboratorCommand(
            Guid.NewGuid(),
            new(Guid.NewGuid(), Guid.NewGuid()));

        await handler.Handle(command, default);

        Assert.AreEqual(1, repo.Items.Count);
    }
}

internal class FakeRepo : ICollaborationRepository
{
    public List<Collaboration> Items = new();

    public Task AddAsync(Collaboration collaboration)
    {
        Items.Add(collaboration);
        return Task.CompletedTask;
    }

    public Task RemoveAsync(Guid noteId, Guid collaboratorUserId) => Task.CompletedTask;

    public Task<Collaboration?> GetAsync(Guid noteId, Guid collaboratorUserId) =>
        Task.FromResult<Collaboration?>(null);

    public Task<List<Collaboration>> GetByNoteIdAsync(Guid noteId) =>
        Task.FromResult(Items);
}
