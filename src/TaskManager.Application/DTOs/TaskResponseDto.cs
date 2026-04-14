using TaskManager.Domain.Enums;

namespace TaskManager.Application.DTOs;

/// <summary>
/// DTO returned in API responses representing a task.
/// </summary>
public record TaskResponseDto(
    Guid Id,
    string Title,
    string? Description,
    DateTime? DueDate,
    TaskItemStatus Status,
    string StatusDescription,
    DateTime CreatedAt,
    DateTime UpdatedAt
);
