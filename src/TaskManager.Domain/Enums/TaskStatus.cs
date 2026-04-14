namespace TaskManager.Domain.Enums;

/// <summary>
/// Represents the possible statuses of a task.
/// </summary>
public enum TaskItemStatus
{
    /// <summary>Task has been created but not started.</summary>
    Pending = 1,

    /// <summary>Task is currently being worked on.</summary>
    InProgress = 2,

    /// <summary>Task has been completed.</summary>
    Completed = 3
}
