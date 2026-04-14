using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using TaskManager.Application.DTOs;
using TaskManager.Application.Services;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Interfaces;
using Xunit;
using DomainTaskStatus = TaskManager.Domain.Enums.TaskItemStatus;

namespace TaskManager.Tests.Services;

public class TaskServiceTests
{
    private readonly Mock<ITaskRepository> _repositoryMock;
    private readonly Mock<ILogger<TaskService>> _loggerMock;
    private readonly TaskService _service;

    public TaskServiceTests()
    {
        _repositoryMock = new Mock<ITaskRepository>();
        _loggerMock = new Mock<ILogger<TaskService>>();
        _service = new TaskService(_repositoryMock.Object, _loggerMock.Object);
    }

    // ─── GetAllAsync ─────────────────────────────────────────────────────────

    [Fact]
    public async Task GetAllAsync_ShouldReturnAllTasks_WhenNoFilterApplied()
    {
        var tasks = new List<TaskItem>
        {
            new("Task 1", null, null, DomainTaskStatus.Pending),
            new("Task 2", "Desc", null, DomainTaskStatus.InProgress)
        };
        _repositoryMock
            .Setup(r => r.GetAllAsync(null, null))
            .ReturnsAsync(tasks);

        var result = await _service.GetAllAsync(new TaskFilterDto());

        result.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnEmpty_WhenNoTasksExist()
    {
        _repositoryMock
            .Setup(r => r.GetAllAsync(null, null))
            .ReturnsAsync(new List<TaskItem>());

        var result = await _service.GetAllAsync(new TaskFilterDto());

        result.Should().BeEmpty();
    }

    [Fact]
    public async Task GetAllAsync_ShouldPassFilterToRepository()
    {
        _repositoryMock
            .Setup(r => r.GetAllAsync(DomainTaskStatus.Completed, null))
            .ReturnsAsync(new List<TaskItem>());

        await _service.GetAllAsync(new TaskFilterDto(DomainTaskStatus.Completed, null));

        _repositoryMock.Verify(r => r.GetAllAsync(DomainTaskStatus.Completed, null), Times.Once);
    }

    // ─── GetByIdAsync ─────────────────────────────────────────────────────────

    [Fact]
    public async Task GetByIdAsync_ShouldReturnTask_WhenTaskExists()
    {
        var task = new TaskItem("Title", "Desc", null, DomainTaskStatus.Pending);
        _repositoryMock
            .Setup(r => r.GetByIdAsync(task.Id))
            .ReturnsAsync(task);

        var result = await _service.GetByIdAsync(task.Id);

        result.Should().NotBeNull();
        result!.Id.Should().Be(task.Id);
        result.Title.Should().Be("Title");
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnNull_WhenTaskDoesNotExist()
    {
        _repositoryMock
            .Setup(r => r.GetByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync((TaskItem?)null);

        var result = await _service.GetByIdAsync(Guid.NewGuid());

        result.Should().BeNull();
    }

    // ─── CreateAsync ─────────────────────────────────────────────────────────

    [Fact]
    public async Task CreateAsync_ShouldReturnCreatedTask_WithValidInput()
    {
        var dto = new CreateTaskDto("New Task", "Description", null, DomainTaskStatus.Pending);
        _repositoryMock
            .Setup(r => r.AddAsync(It.IsAny<TaskItem>()))
            .ReturnsAsync((TaskItem t) => t);

        var result = await _service.CreateAsync(dto);

        result.Should().NotBeNull();
        result.Title.Should().Be("New Task");
        result.Status.Should().Be(DomainTaskStatus.Pending);
        result.Id.Should().NotBeEmpty();
        _repositoryMock.Verify(r => r.AddAsync(It.IsAny<TaskItem>()), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_ShouldSetStatusDescription_ForPending()
    {
        var dto = new CreateTaskDto("Task", null, null, DomainTaskStatus.Pending);
        _repositoryMock
            .Setup(r => r.AddAsync(It.IsAny<TaskItem>()))
            .ReturnsAsync((TaskItem t) => t);

        var result = await _service.CreateAsync(dto);

        result.StatusDescription.Should().Be("Pendente");
    }

    [Fact]
    public async Task CreateAsync_ShouldSetStatusDescription_ForInProgress()
    {
        var dto = new CreateTaskDto("Task", null, null, DomainTaskStatus.InProgress);
        _repositoryMock
            .Setup(r => r.AddAsync(It.IsAny<TaskItem>()))
            .ReturnsAsync((TaskItem t) => t);

        var result = await _service.CreateAsync(dto);

        result.StatusDescription.Should().Be("Em progresso");
    }

    [Fact]
    public async Task CreateAsync_ShouldSetStatusDescription_ForCompleted()
    {
        var dto = new CreateTaskDto("Task", null, null, DomainTaskStatus.Completed);
        _repositoryMock
            .Setup(r => r.AddAsync(It.IsAny<TaskItem>()))
            .ReturnsAsync((TaskItem t) => t);

        var result = await _service.CreateAsync(dto);

        result.StatusDescription.Should().Be("Concluída");
    }

    [Fact]
    public async Task CreateAsync_ShouldPreserveDueDate_WhenProvided()
    {
        var dueDate = DateTime.UtcNow.AddDays(7);
        var dto = new CreateTaskDto("Task", null, dueDate, DomainTaskStatus.Pending);
        _repositoryMock
            .Setup(r => r.AddAsync(It.IsAny<TaskItem>()))
            .ReturnsAsync((TaskItem t) => t);

        var result = await _service.CreateAsync(dto);

        result.DueDate.Should().BeCloseTo(dueDate, TimeSpan.FromSeconds(1));
    }

    // ─── UpdateAsync ─────────────────────────────────────────────────────────

    [Fact]
    public async Task UpdateAsync_ShouldReturnUpdatedTask_WhenTaskExists()
    {
        var task = new TaskItem("Old Title", null, null, DomainTaskStatus.Pending);
        var dto = new UpdateTaskDto("New Title", "New Desc", null, DomainTaskStatus.InProgress);

        _repositoryMock.Setup(r => r.GetByIdAsync(task.Id)).ReturnsAsync(task);
        _repositoryMock.Setup(r => r.UpdateAsync(It.IsAny<TaskItem>())).ReturnsAsync((TaskItem t) => t);

        var result = await _service.UpdateAsync(task.Id, dto);

        result.Should().NotBeNull();
        result!.Title.Should().Be("New Title");
        result.Status.Should().Be(DomainTaskStatus.InProgress);
        _repositoryMock.Verify(r => r.UpdateAsync(It.IsAny<TaskItem>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_ShouldReturnNull_WhenTaskDoesNotExist()
    {
        _repositoryMock
            .Setup(r => r.GetByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync((TaskItem?)null);

        var dto = new UpdateTaskDto("Title", null, null, DomainTaskStatus.Pending);
        var result = await _service.UpdateAsync(Guid.NewGuid(), dto);

        result.Should().BeNull();
        _repositoryMock.Verify(r => r.UpdateAsync(It.IsAny<TaskItem>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_ShouldNotCallRepository_WhenTaskNotFound()
    {
        _repositoryMock
            .Setup(r => r.GetByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync((TaskItem?)null);

        await _service.UpdateAsync(Guid.NewGuid(), new UpdateTaskDto("T", null, null, DomainTaskStatus.Pending));

        _repositoryMock.Verify(r => r.UpdateAsync(It.IsAny<TaskItem>()), Times.Never);
    }

    // ─── DeleteAsync ─────────────────────────────────────────────────────────

    [Fact]
    public async Task DeleteAsync_ShouldReturnTrue_WhenTaskExists()
    {
        var id = Guid.NewGuid();
        _repositoryMock.Setup(r => r.ExistsAsync(id)).ReturnsAsync(true);
        _repositoryMock.Setup(r => r.DeleteAsync(id)).Returns(Task.CompletedTask);

        var result = await _service.DeleteAsync(id);

        result.Should().BeTrue();
        _repositoryMock.Verify(r => r.DeleteAsync(id), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_ShouldReturnFalse_WhenTaskDoesNotExist()
    {
        _repositoryMock
            .Setup(r => r.ExistsAsync(It.IsAny<Guid>()))
            .ReturnsAsync(false);

        var result = await _service.DeleteAsync(Guid.NewGuid());

        result.Should().BeFalse();
        _repositoryMock.Verify(r => r.DeleteAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_ShouldNotCallDelete_WhenTaskNotFound()
    {
        _repositoryMock
            .Setup(r => r.ExistsAsync(It.IsAny<Guid>()))
            .ReturnsAsync(false);

        await _service.DeleteAsync(Guid.NewGuid());

        _repositoryMock.Verify(r => r.DeleteAsync(It.IsAny<Guid>()), Times.Never);
    }
}
