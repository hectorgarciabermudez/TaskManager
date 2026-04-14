using TaskManager.Domain.Entities;
using TaskManager.Domain.Enums;

namespace TaskManager.Domain.Interfaces;

/// <summary>
/// Defines the contract for task data access operations.
/// Follows the Repository pattern and ISP (Interface Segregation Principle).
/// </summary>
public interface ITaskRepository
{
    /// <summary>Retrieves all tasks, optionally filtered by status and/or due date.</summary>
    Task<IEnumerable<TaskItem>> GetAllAsync(TaskItemStatus? status = null, DateTime? dueDate = null);

    /// <summary>Retrieves a single task by its unique identifier.</summary>
    Task<TaskItem?> GetByIdAsync(Guid id);

    /// <summary>Adds a new task to the data store.</summary>
    Task<TaskItem> AddAsync(TaskItem task);

    /// <summary>Updates an existing task in the data store.</summary>
    Task<TaskItem> UpdateAsync(TaskItem task);

    /// <summary>Deletes a task by its unique identifier.</summary>
    Task DeleteAsync(Guid id);

    /// <summary>Checks whether a task with the given ID exists.</summary>
    Task<bool> ExistsAsync(Guid id);
}
