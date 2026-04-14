using TaskManager.Domain.Enums;

namespace TaskManager.Application.DTOs;

/// <summary>
/// DTO used when creating a new task.
/// </summary>
public record CreateTaskDto(
    string Title,
    string? Description,
    DateTime? DueDate,
    TaskItemStatus Status
);
