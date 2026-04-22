namespace CollaborationService.Domain.Enums;

// Defines access level
// Even if we start simple, design must support future expansion
public enum Permission
{
    Viewer = 0,  // Read-only access
    Editor = 1   // Can modify note
}
