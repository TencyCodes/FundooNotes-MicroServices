using CollaborationService.Domain.Entities;

namespace CollaborationService.Application.Interfaces;

public interface ICollaborationRepository
{
    Task AddAsync(Collaboration collaboration);

    Task RemoveAsync(Guid noteId, Guid collaboratorUserId);

    Task<Collaboration?> GetAsync(Guid noteId, Guid collaboratorUserId);

    Task<List<Collaboration>> GetByNoteIdAsync(Guid noteId);
}
