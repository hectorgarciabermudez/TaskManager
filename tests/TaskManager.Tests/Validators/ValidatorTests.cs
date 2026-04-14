using FluentAssertions;
using TaskManager.Application.DTOs;
using TaskManager.Application.Validators;
using TaskManager.Domain.Enums;
using Xunit;

namespace TaskManager.Tests.Validators;

public class CreateTaskDtoValidatorTests
{
    private readonly CreateTaskDtoValidator _validator = new();

    [Fact]
    public void ShouldPass_WhenAllRequiredFieldsAreValid()
    {
        var dto = new CreateTaskDto("Valid Title", null, null, TaskItemStatus.Pending);
        var result = _validator.Validate(dto);
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void ShouldFail_WhenTitleIsEmpty()
    {
        var dto = new CreateTaskDto("", null, null, TaskItemStatus.Pending);
        var result = _validator.Validate(dto);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Title");
    }

    [Fact]
    public void ShouldFail_WhenTitleExceeds200Characters()
    {
        var dto = new CreateTaskDto(new string('A', 201), null, null, TaskItemStatus.Pending);
        var result = _validator.Validate(dto);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Title");
    }

    [Fact]
    public void ShouldFail_WhenDescriptionExceeds1000Characters()
    {
        var dto = new CreateTaskDto("Title", new string('A', 1001), null, TaskItemStatus.Pending);
        var result = _validator.Validate(dto);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Description");
    }

    [Fact]
    public void ShouldPass_WhenDescriptionIsNull()
    {
        var dto = new CreateTaskDto("Title", null, null, TaskItemStatus.Pending);
        var result = _validator.Validate(dto);
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void ShouldFail_WhenDueDateIsInThePast()
    {
        var dto = new CreateTaskDto("Title", null, DateTime.UtcNow.AddDays(-1), TaskItemStatus.Pending);
        var result = _validator.Validate(dto);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "DueDate");
    }

    [Fact]
    public void ShouldPass_WhenDueDateIsInTheFuture()
    {
        var dto = new CreateTaskDto("Title", null, DateTime.UtcNow.AddDays(1), TaskItemStatus.Pending);
        var result = _validator.Validate(dto);
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void ShouldPass_WhenDueDateIsNull()
    {
        var dto = new CreateTaskDto("Title", null, null, TaskItemStatus.InProgress);
        var result = _validator.Validate(dto);
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void ShouldFail_WhenStatusIsInvalid()
    {
        var dto = new CreateTaskDto("Title", null, null, (TaskItemStatus)99);
        var result = _validator.Validate(dto);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Status");
    }

    [Theory]
    [InlineData(TaskItemStatus.Pending)]
    [InlineData(TaskItemStatus.InProgress)]
    [InlineData(TaskItemStatus.Completed)]
    public void ShouldPass_ForAllValidStatuses(TaskItemStatus status)
    {
        var dto = new CreateTaskDto("Title", null, null, status);
        var result = _validator.Validate(dto);
        result.IsValid.Should().BeTrue();
    }
}

public class UpdateTaskDtoValidatorTests
{
    private readonly UpdateTaskDtoValidator _validator = new();

    [Fact]
    public void ShouldPass_WhenAllFieldsAreValid()
    {
        var dto = new UpdateTaskDto("Updated Title", "New description", null, TaskItemStatus.InProgress);
        var result = _validator.Validate(dto);
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void ShouldFail_WhenTitleIsEmpty()
    {
        var dto = new UpdateTaskDto("", null, null, TaskItemStatus.Pending);
        var result = _validator.Validate(dto);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Title");
    }

    [Fact]
    public void ShouldFail_WhenTitleExceeds200Characters()
    {
        var dto = new UpdateTaskDto(new string('X', 201), null, null, TaskItemStatus.Pending);
        var result = _validator.Validate(dto);
        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void ShouldFail_WhenDueDateIsInThePast()
    {
        var dto = new UpdateTaskDto("Title", null, DateTime.UtcNow.AddDays(-1), TaskItemStatus.Pending);
        var result = _validator.Validate(dto);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "DueDate");
    }
}
