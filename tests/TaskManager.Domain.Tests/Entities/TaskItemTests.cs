using FluentAssertions;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Enums;
using TaskManager.Domain.Events;
using Xunit;

namespace TaskManager.Domain.Tests.Entities;

public class TaskItemTests
{
    [Fact]
    public void Constructor_WithValidData_ShouldCreateTaskItem()
    {
        // Arrange
        var title = "Test Task";
        var description = "Test Description";
        var priority = Priority.High;
        var dueDate = DateTime.UtcNow.AddDays(7);

        // Act
        var task = new TaskItem(title, description, priority, dueDate);

        // Assert
        task.Title.Should().Be(title);
        task.Description.Should().Be(description);
        task.Priority.Should().Be(priority);
        task.DueDate.Should().Be(dueDate);
        task.Status.Should().Be(TaskItemStatus.Todo);
        task.CompletedAt.Should().BeNull();
        task.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        task.DomainEvents.Should().HaveCount(1);
        task.DomainEvents.First().Should().BeOfType<TaskCreatedEvent>();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Constructor_WithInvalidTitle_ShouldThrowArgumentException(string invalidTitle)
    {
        // Act & Assert
        var act = () => new TaskItem(invalidTitle, "Description", Priority.Medium);
        act.Should().Throw<ArgumentException>().WithMessage("Title cannot be empty*");
    }

    [Fact]
    public void UpdateTitle_WithValidTitle_ShouldUpdateTitleAndAddEvent()
    {
        // Arrange
        var task = new TaskItem("Original Title", "Description", Priority.Medium);
        task.ClearDomainEvents(); // Clear creation event
        var newTitle = "Updated Title";

        // Act
        task.UpdateTitle(newTitle);

        // Assert
        task.Title.Should().Be(newTitle);
        task.UpdatedAt.Should().NotBeNull();
        task.DomainEvents.Should().HaveCount(1);
        task.DomainEvents.First().Should().BeOfType<TaskUpdatedEvent>();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void UpdateTitle_WithInvalidTitle_ShouldThrowArgumentException(string invalidTitle)
    {
        // Arrange
        var task = new TaskItem("Original Title", "Description", Priority.Medium);

        // Act & Assert
        var act = () => task.UpdateTitle(invalidTitle);
        act.Should().Throw<ArgumentException>().WithMessage("Title cannot be empty*");
    }

    [Fact]
    public void MarkAsInProgress_FromTodoStatus_ShouldUpdateStatusAndAddEvent()
    {
        // Arrange
        var task = new TaskItem("Test Task", "Description", Priority.Medium);
        task.ClearDomainEvents(); // Clear creation event

        // Act
        task.MarkAsInProgress();

        // Assert
        task.Status.Should().Be(TaskItemStatus.InProgress);
        task.UpdatedAt.Should().NotBeNull();
        task.DomainEvents.Should().HaveCount(1);
        var statusEvent = task.DomainEvents.First().Should().BeOfType<TaskStatusChangedEvent>().Subject;
        statusEvent.NewStatus.Should().Be(TaskItemStatus.InProgress);
    }

    [Fact]
    public void MarkAsInProgress_FromDoneStatus_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var task = new TaskItem("Test Task", "Description", Priority.Medium);
        task.MarkAsCompleted();

        // Act & Assert
        var act = () => task.MarkAsInProgress();
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("Cannot change status of completed task");
    }

    [Fact]
    public void MarkAsCompleted_FromValidStatus_ShouldUpdateStatusAndAddEvent()
    {
        // Arrange
        var task = new TaskItem("Test Task", "Description", Priority.Medium);
        task.MarkAsInProgress();
        task.ClearDomainEvents(); // Clear previous events

        // Act
        task.MarkAsCompleted();

        // Assert
        task.Status.Should().Be(TaskItemStatus.Done);
        task.CompletedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        task.UpdatedAt.Should().NotBeNull();
        task.DomainEvents.Should().HaveCount(1);
        task.DomainEvents.First().Should().BeOfType<TaskCompletedEvent>();
    }

    [Fact]
    public void MarkAsCompleted_FromCancelledStatus_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var task = new TaskItem("Test Task", "Description", Priority.Medium);
        task.MarkAsCancelled();

        // Act & Assert
        var act = () => task.MarkAsCompleted();
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("Cannot complete a cancelled task");
    }

    [Fact]
    public void MarkAsCancelled_FromValidStatus_ShouldUpdateStatusAndAddEvent()
    {
        // Arrange
        var task = new TaskItem("Test Task", "Description", Priority.Medium);
        task.ClearDomainEvents(); // Clear creation event

        // Act
        task.MarkAsCancelled();

        // Assert
        task.Status.Should().Be(TaskItemStatus.Cancelled);
        task.UpdatedAt.Should().NotBeNull();
        task.DomainEvents.Should().HaveCount(1);
        var statusEvent = task.DomainEvents.First().Should().BeOfType<TaskStatusChangedEvent>().Subject;
        statusEvent.NewStatus.Should().Be(TaskItemStatus.Cancelled);
    }

    [Fact]
    public void MarkAsCancelled_FromDoneStatus_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var task = new TaskItem("Test Task", "Description", Priority.Medium);
        task.MarkAsCompleted();

        // Act & Assert
        var act = () => task.MarkAsCancelled();
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("Cannot cancel a completed task");
    }

    [Fact]
    public void Reopen_FromDoneStatus_ShouldUpdateStatusAndAddEvent()
    {
        // Arrange
        var task = new TaskItem("Test Task", "Description", Priority.Medium);
        task.MarkAsCompleted();
        task.ClearDomainEvents(); // Clear previous events

        // Act
        task.Reopen();

        // Assert
        task.Status.Should().Be(TaskItemStatus.Todo);
        task.CompletedAt.Should().BeNull();
        task.UpdatedAt.Should().NotBeNull();
        task.DomainEvents.Should().HaveCount(1);
        var statusEvent = task.DomainEvents.First().Should().BeOfType<TaskStatusChangedEvent>().Subject;
        statusEvent.NewStatus.Should().Be(TaskItemStatus.Todo);
    }

    [Fact]
    public void Reopen_FromInProgressStatus_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var task = new TaskItem("Test Task", "Description", Priority.Medium);
        task.MarkAsInProgress();

        // Act & Assert
        var act = () => task.Reopen();
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("Can only reopen completed or cancelled tasks");
    }

    [Theory]
    [InlineData(TaskItemStatus.Todo, true)]
    [InlineData(TaskItemStatus.InProgress, true)]
    [InlineData(TaskItemStatus.Done, false)]
    [InlineData(TaskItemStatus.Cancelled, true)]
    public void IsOverdue_WithDueDateInPast_ShouldReturnCorrectValue(TaskItemStatus status, bool expectedOverdue)
    {
        // Arrange
        var task = new TaskItem("Test Task", "Description", Priority.Medium, DateTime.UtcNow.AddDays(-1));
        
        // Set the status based on the test case
        switch (status)
        {
            case TaskItemStatus.InProgress:
                task.MarkAsInProgress();
                break;
            case TaskItemStatus.Done:
                task.MarkAsCompleted();
                break;
            case TaskItemStatus.Cancelled:
                task.MarkAsCancelled();
                break;
        }

        // Act
        var isOverdue = task.IsOverdue();

        // Assert
        isOverdue.Should().Be(expectedOverdue);
    }

    [Fact]
    public void IsOverdue_WithNoDueDate_ShouldReturnFalse()
    {
        // Arrange
        var task = new TaskItem("Test Task", "Description", Priority.Medium);

        // Act
        var isOverdue = task.IsOverdue();

        // Assert
        isOverdue.Should().BeFalse();
    }

    [Fact]
    public void IsOverdue_WithFutureDueDate_ShouldReturnFalse()
    {
        // Arrange
        var task = new TaskItem("Test Task", "Description", Priority.Medium, DateTime.UtcNow.AddDays(1));

        // Act
        var isOverdue = task.IsOverdue();

        // Assert
        isOverdue.Should().BeFalse();
    }
}

