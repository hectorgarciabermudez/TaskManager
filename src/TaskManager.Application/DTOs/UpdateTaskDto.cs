using TaskManager.Domain.Enums;

namespace TaskManager.Application.DTOs;

/// <summary>
/// DTO used when updating an existing task.
/// </summary>
public record UpdateTaskDto(
    string Title,
    string? Description,
    DateTime? DueDate,
    TaskItemStatus Status
);
