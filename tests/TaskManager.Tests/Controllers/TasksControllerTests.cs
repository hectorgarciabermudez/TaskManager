using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using TaskManager.API.Controllers;
using TaskManager.Application.DTOs;
using TaskManager.Application.Interfaces;
using TaskManager.Domain.Enums;
using Xunit;

namespace TaskManager.Tests.Controllers;

public class TasksControllerTests
{
    private readonly Mock<ITaskService> _serviceMock;
    private readonly Mock<ILogger<TasksController>> _loggerMock;
    private readonly TasksController _controller;

    public TasksControllerTests()
    {
        _serviceMock = new Mock<ITaskService>();
        _loggerMock = new Mock<ILogger<TasksController>>();
        _controller = new TasksController(_serviceMock.Object, _loggerMock.Object);
    }

    private static TaskResponseDto MakeResponse(Guid? id = null) => new(
        id ?? Guid.NewGuid(),
        "Title",
        null,
        null,
        TaskItemStatus.Pending,
        "Pendente",
        DateTime.UtcNow,
        DateTime.UtcNow
    );

    // ─── GetAll ───────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetAll_ShouldReturn200_WithListOfTasks()
    {
        _serviceMock
            .Setup(s => s.GetAllAsync(It.IsAny<TaskFilterDto>()))
            .ReturnsAsync(new[] { MakeResponse(), MakeResponse() });

        var result = await _controller.GetAll();

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var tasks = ok.Value.Should().BeAssignableTo<IEnumerable<TaskResponseDto>>().Subject;
        tasks.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetAll_ShouldReturn200_WithEmptyList_WhenNoTasksExist()
    {
        _serviceMock
            .Setup(s => s.GetAllAsync(It.IsAny<TaskFilterDto>()))
            .ReturnsAsync(new List<TaskResponseDto>());

        var result = await _controller.GetAll();

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var tasks = ok.Value.Should().BeAssignableTo<IEnumerable<TaskResponseDto>>().Subject;
        tasks.Should().BeEmpty();
    }

    [Fact]
    public async Task GetAll_ShouldPassFilterToService()
    {
        _serviceMock
            .Setup(s => s.GetAllAsync(It.IsAny<TaskFilterDto>()))
            .ReturnsAsync(new List<TaskResponseDto>());

        await _controller.GetAll(TaskItemStatus.Completed, null);

        _serviceMock.Verify(s => s.GetAllAsync(
            It.Is<TaskFilterDto>(f => f.Status == TaskItemStatus.Completed)), Times.Once);
    }

    // ─── GetById ─────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetById_ShouldReturn200_WhenTaskExists()
    {
        var id = Guid.NewGuid();
        _serviceMock.Setup(s => s.GetByIdAsync(id)).ReturnsAsync(MakeResponse(id));

        var result = await _controller.GetById(id);

        result.Should().BeOfType<OkObjectResult>();
    }

    [Fact]
    public async Task GetById_ShouldReturn404_WhenTaskDoesNotExist()
    {
        _serviceMock
            .Setup(s => s.GetByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync((TaskResponseDto?)null);

        var result = await _controller.GetById(Guid.NewGuid());

        result.Should().BeOfType<NotFoundObjectResult>();
    }

    [Fact]
    public async Task GetById_ShouldReturnCorrectTask()
    {
        var id = Guid.NewGuid();
        var response = MakeResponse(id);
        _serviceMock.Setup(s => s.GetByIdAsync(id)).ReturnsAsync(response);

        var result = await _controller.GetById(id);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var task = ok.Value.Should().BeOfType<TaskResponseDto>().Subject;
        task.Id.Should().Be(id);
    }

    // ─── Create ───────────────────────────────────────────────────────────────

    [Fact]
    public async Task Create_ShouldReturn201_WithCreatedTask()
    {
        var dto = new CreateTaskDto("Title", null, null, TaskItemStatus.Pending);
        var response = MakeResponse();
        _serviceMock.Setup(s => s.CreateAsync(dto)).ReturnsAsync(response);

        var result = await _controller.Create(dto);

        var created = result.Should().BeOfType<CreatedAtActionResult>().Subject;
        created.StatusCode.Should().Be(201);
    }

    [Fact]
    public async Task Create_ShouldReturnCreatedTaskInBody()
    {
        var dto = new CreateTaskDto("Title", null, null, TaskItemStatus.Pending);
        var response = MakeResponse();
        _serviceMock.Setup(s => s.CreateAsync(dto)).ReturnsAsync(response);

        var result = await _controller.Create(dto);

        var created = result.Should().BeOfType<CreatedAtActionResult>().Subject;
        created.Value.Should().BeOfType<TaskResponseDto>();
    }

    [Fact]
    public async Task Create_ShouldPointToGetByIdAction()
    {
        var dto = new CreateTaskDto("Title", null, null, TaskItemStatus.Pending);
        _serviceMock.Setup(s => s.CreateAsync(dto)).ReturnsAsync(MakeResponse());

        var result = await _controller.Create(dto);

        var created = result.Should().BeOfType<CreatedAtActionResult>().Subject;
        created.ActionName.Should().Be(nameof(TasksController.GetById));
    }

    // ─── Update ───────────────────────────────────────────────────────────────

    [Fact]
    public async Task Update_ShouldReturn200_WhenTaskExists()
    {
        var id = Guid.NewGuid();
        var dto = new UpdateTaskDto("Updated", null, null, TaskItemStatus.InProgress);
        _serviceMock.Setup(s => s.UpdateAsync(id, dto)).ReturnsAsync(MakeResponse(id));

        var result = await _controller.Update(id, dto);

        result.Should().BeOfType<OkObjectResult>();
    }

    [Fact]
    public async Task Update_ShouldReturn404_WhenTaskDoesNotExist()
    {
        _serviceMock
            .Setup(s => s.UpdateAsync(It.IsAny<Guid>(), It.IsAny<UpdateTaskDto>()))
            .ReturnsAsync((TaskResponseDto?)null);

        var result = await _controller.Update(Guid.NewGuid(),
            new UpdateTaskDto("T", null, null, TaskItemStatus.Pending));

        result.Should().BeOfType<NotFoundObjectResult>();
    }

    // ─── Delete ───────────────────────────────────────────────────────────────

    [Fact]
    public async Task Delete_ShouldReturn204_WhenTaskExists()
    {
        var id = Guid.NewGuid();
        _serviceMock.Setup(s => s.DeleteAsync(id)).ReturnsAsync(true);

        var result = await _controller.Delete(id);

        result.Should().BeOfType<NoContentResult>();
    }

    [Fact]
    public async Task Delete_ShouldReturn404_WhenTaskDoesNotExist()
    {
        _serviceMock
            .Setup(s => s.DeleteAsync(It.IsAny<Guid>()))
            .ReturnsAsync(false);

        var result = await _controller.Delete(Guid.NewGuid());

        result.Should().BeOfType<NotFoundObjectResult>();
    }
}
