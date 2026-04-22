using LabelService.Domain.Entities;

namespace LabelService.Application.Interfaces;

public interface ILabelMappingRepository
{
    Task AddAsync(NoteLabelMapping mapping);

    Task<List<NoteLabelMapping>> GetByNoteIdAsync(Guid noteId);

    Task RemoveAsync(Guid noteId, Guid labelId);
}