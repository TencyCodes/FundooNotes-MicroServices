using CollaborationService.Domain.Common;

using CollaborationService.Domain.Enums;

namespace CollaborationService.Domain.Entities;

public class Collaboration : BaseEntity
{
    // -------------------------------
    // CORE IDENTIFIERS
    // -------------------------------

    public Guid NoteId { get; private set; }              // Note being shared

    public Guid OwnerUserId { get; private set; }         // Original owner of note

    public Guid CollaboratorUserId { get; private set; }  // User receiving access

    public Permission Permission { get; private set; }    // Access level

    // -------------------------------
    // CONSTRUCTOR (ENFORCES RULES)
    // -------------------------------
    public Collaboration(
        Guid noteId,
        Guid ownerUserId,
        Guid collaboratorUserId,
        Permission permission = Permission.Viewer)
    {
        if (noteId == Guid.Empty)
            throw new ArgumentException("NoteId is required");

        if (ownerUserId == Guid.Empty)
            throw new ArgumentException("OwnerUserId is required");

        if (collaboratorUserId == Guid.Empty)
            throw new ArgumentException("CollaboratorUserId is required");

        if (ownerUserId == collaboratorUserId)
            throw new InvalidOperationException("Owner cannot be a collaborator");

        NoteId = noteId;
        OwnerUserId = ownerUserId;
        CollaboratorUserId = collaboratorUserId;
        Permission = permission;
    }

    // -------------------------------
    // DOMAIN BEHAVIOR
    // -------------------------------

    public void ChangePermission(Permission newPermission)
    {
        if (Permission == newPermission)
            return;

        Permission = newPermission;
        MarkUpdated();
    }
}
