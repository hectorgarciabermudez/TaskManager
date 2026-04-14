using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using TaskManager.Application.DTOs;
using TaskManager.Domain.Enums;
using Xunit;

namespace TaskManager.Tests.Integration;

/// <summary>
/// Integration tests that spin up a real in-memory server using WebApplicationFactory.
/// These tests validate the full HTTP pipeline: routing, validation, service, and repository.
/// </summary>
public class TasksIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public TasksIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    // ─── POST /api/tasks ─────────────────────────────────────────────────────

    [Fact]
    public async Task POST_CreateTask_ShouldReturn201_WithUniqueId()
    {
        var dto = new CreateTaskDto("Integration Task", "Test desc", null, TaskItemStatus.Pending);

        var response = await _client.PostAsJsonAsync("/api/tasks", dto);

        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var body = await response.Content.ReadAsStringAsync();
        var task = JsonSerializer.Deserialize<TaskResponseDto>(body, JsonOptions);

        task.Should().NotBeNull();
        task!.Id.Should().NotBeEmpty();
        task.Title.Should().Be("Integration Task");
    }

    [Fact]
    public async Task POST_CreateTask_ShouldReturn400_WhenTitleIsEmpty()
    {
        var dto = new CreateTaskDto("", null, null, TaskItemStatus.Pending);

        var response = await _client.PostAsJsonAsync("/api/tasks", dto);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task POST_TwoTasks_ShouldReturn_DifferentIds()
    {
        var dto = new CreateTaskDto("Task A", null, null, TaskItemStatus.Pending);

        var r1 = await _client.PostAsJsonAsync("/api/tasks", dto);
        var r2 = await _client.PostAsJsonAsync("/api/tasks", dto);

        var t1 = JsonSerializer.Deserialize<TaskResponseDto>(
            await r1.Content.ReadAsStringAsync(), JsonOptions);
        var t2 = JsonSerializer.Deserialize<TaskResponseDto>(
            await r2.Content.ReadAsStringAsync(), JsonOptions);

        t1!.Id.Should().NotBe(t2!.Id);
    }

    // ─── GET /api/tasks ──────────────────────────────────────────────────────

    [Fact]
    public async Task GET_AllTasks_ShouldReturn200()
    {
        var response = await _client.GetAsync("/api/tasks");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task GET_AllTasks_ShouldReturnCreatedTask()
    {
        var dto = new CreateTaskDto("Listed Task", null, null, TaskItemStatus.InProgress);
        await _client.PostAsJsonAsync("/api/tasks", dto);

        var response = await _client.GetAsync("/api/tasks");
        var body = await response.Content.ReadAsStringAsync();
        var tasks = JsonSerializer.Deserialize<List<TaskResponseDto>>(body, JsonOptions);

        tasks.Should().NotBeEmpty();
        tasks.Should().Contain(t => t.Title == "Listed Task");
    }

    // ─── GET /api/tasks/{id} ──────────────────────────────────────────────────

    [Fact]
    public async Task GET_ById_ShouldReturn200_ForExistingTask()
    {
        var dto = new CreateTaskDto("FindMe Task", null, null, TaskItemStatus.Pending);
        var createResponse = await _client.PostAsJsonAsync("/api/tasks", dto);
        var created = JsonSerializer.Deserialize<TaskResponseDto>(
            await createResponse.Content.ReadAsStringAsync(), JsonOptions);

        var response = await _client.GetAsync($"/api/tasks/{created!.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task GET_ById_ShouldReturn404_ForNonExistentTask()
    {
        var response = await _client.GetAsync($"/api/tasks/{Guid.NewGuid()}");
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    // ─── PUT /api/tasks/{id} ─────────────────────────────────────────────────

    [Fact]
    public async Task PUT_UpdateTask_ShouldReturn200_WithUpdatedData()
    {
        var dto = new CreateTaskDto("Original", null, null, TaskItemStatus.Pending);
        var created = JsonSerializer.Deserialize<TaskResponseDto>(
            await (await _client.PostAsJsonAsync("/api/tasks", dto)).Content.ReadAsStringAsync(),
            JsonOptions);

        var updateDto = new UpdateTaskDto("Updated Title", "New desc", null, TaskItemStatus.Completed);
        var response = await _client.PutAsJsonAsync($"/api/tasks/{created!.Id}", updateDto);

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var updated = JsonSerializer.Deserialize<TaskResponseDto>(
            await response.Content.ReadAsStringAsync(), JsonOptions);

        updated!.Title.Should().Be("Updated Title");
        updated.Status.Should().Be(TaskItemStatus.Completed);
    }

    [Fact]
    public async Task PUT_UpdateTask_ShouldReturn404_ForNonExistentTask()
    {
        var dto = new UpdateTaskDto("Title", null, null, TaskItemStatus.Pending);
        var response = await _client.PutAsJsonAsync($"/api/tasks/{Guid.NewGuid()}", dto);
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    // ─── DELETE /api/tasks/{id} ───────────────────────────────────────────────

    [Fact]
    public async Task DELETE_Task_ShouldReturn204()
    {
        var dto = new CreateTaskDto("To Delete", null, null, TaskItemStatus.Pending);
        var created = JsonSerializer.Deserialize<TaskResponseDto>(
            await (await _client.PostAsJsonAsync("/api/tasks", dto)).Content.ReadAsStringAsync(),
            JsonOptions);

        var response = await _client.DeleteAsync($"/api/tasks/{created!.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task DELETE_Task_ShouldReturn404_WhenNotFound()
    {
        var response = await _client.DeleteAsync($"/api/tasks/{Guid.NewGuid()}");
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task DELETE_Task_ShouldRemoveFromList()
    {
        var dto = new CreateTaskDto("Will Be Deleted", null, null, TaskItemStatus.Pending);
        var created = JsonSerializer.Deserialize<TaskResponseDto>(
            await (await _client.PostAsJsonAsync("/api/tasks", dto)).Content.ReadAsStringAsync(),
            JsonOptions);

        await _client.DeleteAsync($"/api/tasks/{created!.Id}");

        var getResponse = await _client.GetAsync($"/api/tasks/{created.Id}");
        getResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}
