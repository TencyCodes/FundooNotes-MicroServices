namespace LabelService.Application.DTOs;

public record RenameLabelDto(Guid LabelId, string NewName);