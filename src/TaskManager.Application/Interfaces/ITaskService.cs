using TaskManager.Application.DTOs;
using TaskManager.Domain.Enums;

namespace TaskManager.Application.Interfaces;

/// <summary>
/// Defines the business logic contract for task management.
/// Follows SRP and DIP from SOLID principles.
/// </summary>
public interface ITaskService
{
    /// <summary>Returns all tasks, optionally filtered.</summary>
    Task<IEnumerable<TaskResponseDto>> GetAllAsync(TaskFilterDto filter);

    /// <summary>Returns a single task by ID, or null if not found.</summary>
    Task<TaskResponseDto?> GetByIdAsync(Guid id);

    /// <summary>Creates a new task and returns the created task DTO.</summary>
    Task<TaskResponseDto> CreateAsync(CreateTaskDto dto);

    /// <summary>Updates an existing task. Returns null if not found.</summary>
    Task<TaskResponseDto?> UpdateAsync(Guid id, UpdateTaskDto dto);

    /// <summary>Deletes a task by ID. Returns false if not found.</summary>
    Task<bool> DeleteAsync(Guid id);
}
