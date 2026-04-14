using Microsoft.Extensions.Logging;
using TaskManager.Application.DTOs;
using TaskManager.Application.Interfaces;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Enums;
using TaskManager.Domain.Interfaces;

namespace TaskManager.Application.Services;

/// <summary>
/// Implements the business logic for task management.
/// Follows SRP: only handles orchestration between domain and repository.
/// </summary>
public class TaskService : ITaskService
{
    private readonly ITaskRepository _repository;
    private readonly ILogger<TaskService> _logger;

    public TaskService(ITaskRepository repository, ILogger<TaskService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<IEnumerable<TaskResponseDto>> GetAllAsync(TaskFilterDto filter)
    {
        _logger.LogInformation("Fetching tasks with filter: Status={Status}, DueDate={DueDate}",
            filter.Status, filter.DueDate);

        var tasks = await _repository.GetAllAsync(filter.Status, filter.DueDate);
        return tasks.Select(MapToDto);
    }

    /// <inheritdoc />
    public async Task<TaskResponseDto?> GetByIdAsync(Guid id)
    {
        _logger.LogInformation("Fetching task with ID: {Id}", id);

        var task = await _repository.GetByIdAsync(id);
        return task is null ? null : MapToDto(task);
    }

    /// <inheritdoc />
    public async Task<TaskResponseDto> CreateAsync(CreateTaskDto dto)
    {
        _logger.LogInformation("Creating new task with title: {Title}", dto.Title);

        var task = new TaskItem(dto.Title, dto.Description, dto.DueDate, dto.Status);
        var created = await _repository.AddAsync(task);

        _logger.LogInformation("Task created successfully with ID: {Id}", created.Id);
        return MapToDto(created);
    }

    /// <inheritdoc />
    public async Task<TaskResponseDto?> UpdateAsync(Guid id, UpdateTaskDto dto)
    {
        _logger.LogInformation("Updating task with ID: {Id}", id);

        var task = await _repository.GetByIdAsync(id);
        if (task is null)
        {
            _logger.LogWarning("Task with ID {Id} not found for update", id);
            return null;
        }

        task.Update(dto.Title, dto.Description, dto.DueDate, dto.Status);
        var updated = await _repository.UpdateAsync(task);

        _logger.LogInformation("Task {Id} updated successfully", id);
        return MapToDto(updated);
    }

    /// <inheritdoc />
    public async Task<bool> DeleteAsync(Guid id)
    {
        _logger.LogInformation("Deleting task with ID: {Id}", id);

        var exists = await _repository.ExistsAsync(id);
        if (!exists)
        {
            _logger.LogWarning("Task with ID {Id} not found for deletion", id);
            return false;
        }

        await _repository.DeleteAsync(id);
        _logger.LogInformation("Task {Id} deleted successfully", id);
        return true;
    }

    /// <summary>Maps a domain TaskItem to a TaskResponseDto.</summary>
    private static TaskResponseDto MapToDto(TaskItem task) => new(
        task.Id,
        task.Title,
        task.Description,
        task.DueDate,
        task.Status,
        GetStatusDescription(task.Status),
        task.CreatedAt,
        task.UpdatedAt
    );

    private static string GetStatusDescription(Domain.Enums.TaskItemStatus status) => status switch
    {
        Domain.Enums.TaskItemStatus.Pending => "Pendente",
        Domain.Enums.TaskItemStatus.InProgress => "Em progresso",
        Domain.Enums.TaskItemStatus.Completed => "Concluída",
        _ => "Desconhecido"
    };
}
