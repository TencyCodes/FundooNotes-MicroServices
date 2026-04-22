using LabelService.Domain.Entities;

namespace LabelService.Application.Interfaces;

public interface ILabelRepository
{
    Task CreateAsync(Label label);

    Task<Label?> GetByIdAsync(Guid id);

    Task<List<Label>> GetByUserIdAsync(Guid userId);

    Task<Label?> GetByNameAsync(Guid userId, string name);

    Task UpdateAsync(Label label);
}