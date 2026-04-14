using TaskManager.Domain.Enums;

namespace TaskManager.Domain.Entities;

/// <summary>
/// Represents a task in the task management system.
/// </summary>
public class TaskItem
{
    /// <summary>Unique identifier for the task.</summary>
    public Guid Id { get; private set; }

    /// <summary>Title of the task (required).</summary>
    public string Title { get; private set; } = string.Empty;

    /// <summary>Optional description providing more details about the task.</summary>
    public string? Description { get; private set; }

    /// <summary>Optional due date for the task.</summary>
    public DateTime? DueDate { get; private set; }

    /// <summary>Current status of the task.</summary>
    public TaskItemStatus Status { get; private set; }

    /// <summary>Timestamp when the task was created.</summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>Timestamp when the task was last updated.</summary>
    public DateTime UpdatedAt { get; private set; }

    // EF Core requires a parameterless constructor
    private TaskItem() { }

    /// <summary>
    /// Creates a new TaskItem with the specified properties.
    /// </summary>
    public TaskItem(string title, string? description, DateTime? dueDate, TaskItemStatus status)
    {
        Id = Guid.NewGuid();
        Title = title;
        Description = description;
        DueDate = dueDate;
        Status = status;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Updates the task with new values.
    /// </summary>
    public void Update(string title, string? description, DateTime? dueDate, TaskItemStatus status)
    {
        Title = title;
        Description = description;
        DueDate = dueDate;
        Status = status;
        UpdatedAt = DateTime.UtcNow;
    }
}
