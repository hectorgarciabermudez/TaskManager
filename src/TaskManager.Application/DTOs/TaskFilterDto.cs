using TaskManager.Domain.Enums;

namespace TaskManager.Application.DTOs;

/// <summary>
/// DTO used for filtering tasks in list queries.
/// </summary>
public record TaskFilterDto(
    TaskItemStatus? Status = null,
    DateTime? DueDate = null
);
