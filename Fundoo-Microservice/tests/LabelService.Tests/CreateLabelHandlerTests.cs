using LabelService.Application.Features.Labels.Commands;
using LabelService.Application.Features.Labels.Handlers;
using LabelService.Application.Interfaces;
using LabelService.Domain.Entities;

namespace LabelService.Tests;

[TestClass]
public class CreateLabelHandlerTests
{
    [TestMethod]
    public async Task Should_Create_Label_When_Not_Duplicate()
    {
        var repo = new FakeLabelRepo();

        var handler = new CreateLabelCommandHandler(repo);

        var command = new CreateLabelCommand(
            Guid.NewGuid(),
            new("Work")
        );

        var result = await handler.Handle(command, default);

        Assert.IsTrue(result != Guid.Empty);
    }
}

class FakeLabelRepo : ILabelRepository
{
    private readonly List<Label> _labels = new();

    public Task CreateAsync(Label label)
    {
        _labels.Add(label);
        return Task.CompletedTask;
    }

    public Task<Label?> GetByIdAsync(Guid id) => Task.FromResult<Label?>(null);

    public Task<List<Label>> GetByUserIdAsync(Guid userId) =>
        Task.FromResult(_labels);

    public Task<Label?> GetByNameAsync(Guid userId, string name)
    {
        return Task.FromResult(
            _labels.FirstOrDefault(l => l.UserId == userId && l.Name.Value == name));
    }

    public Task UpdateAsync(Label label) => Task.CompletedTask;
}
