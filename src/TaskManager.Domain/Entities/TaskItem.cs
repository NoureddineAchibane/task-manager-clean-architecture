using TaskManager.Domain.Common;
using TaskManager.Domain.Enums;
using TaskManager.Domain.Events;

namespace TaskManager.Domain.Entities;

public class TaskItem : BaseEntity
{
    public string Title { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public TaskItemStatus Status { get; private set; }
    public Priority Priority { get; private set; }
    public DateTime? DueDate { get; private set; }
    public DateTime? CompletedAt { get; private set; }

    // Private constructor for EF Core
    private TaskItem() { }

    public TaskItem(string title, string description, Priority priority = Priority.Medium, DateTime? dueDate = null)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title cannot be empty", nameof(title));

        Title = title.Trim();
        Description = description?.Trim() ?? string.Empty;
        Status = TaskItemStatus.Todo;
        Priority = priority;
        DueDate = dueDate;

        AddDomainEvent(new TaskCreatedEvent(this));
    }

    public void UpdateTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title cannot be empty", nameof(title));

        var oldTitle = Title;
        Title = title.Trim();
        SetUpdatedAt();

        AddDomainEvent(new TaskUpdatedEvent(this, $"Title changed from '{oldTitle}' to '{Title}'"));
    }

    public void UpdateDescription(string description)
    {
        Description = description?.Trim() ?? string.Empty;
        SetUpdatedAt();

        AddDomainEvent(new TaskUpdatedEvent(this, "Description updated"));
    }

    public void UpdatePriority(Priority priority)
    {
        var oldPriority = Priority;
        Priority = priority;
        SetUpdatedAt();

        AddDomainEvent(new TaskUpdatedEvent(this, $"Priority changed from {oldPriority} to {Priority}"));
    }

    public void UpdateDueDate(DateTime? dueDate)
    {
        DueDate = dueDate;
        SetUpdatedAt();

        AddDomainEvent(new TaskUpdatedEvent(this, "Due date updated"));
    }

    public void MarkAsInProgress()
    {
        if (Status == TaskItemStatus.Done)
            throw new InvalidOperationException("Cannot change status of completed task");

        if (Status == TaskItemStatus.Cancelled)
            throw new InvalidOperationException("Cannot change status of cancelled task");

        Status = TaskItemStatus.InProgress;
        SetUpdatedAt();

        AddDomainEvent(new TaskStatusChangedEvent(this, TaskItemStatus.InProgress));
    }

    public void MarkAsCompleted()
    {
        if (Status == TaskItemStatus.Cancelled)
            throw new InvalidOperationException("Cannot complete a cancelled task");

        Status = TaskItemStatus.Done;
        CompletedAt = DateTime.UtcNow;
        SetUpdatedAt();

        AddDomainEvent(new TaskCompletedEvent(this));
    }

    public void MarkAsCancelled()
    {
        if (Status == TaskItemStatus.Done)
            throw new InvalidOperationException("Cannot cancel a completed task");

        Status = TaskItemStatus.Cancelled;
        SetUpdatedAt();

        AddDomainEvent(new TaskStatusChangedEvent(this, TaskItemStatus.Cancelled));
    }

    public void Reopen()
    {
        if (Status != TaskItemStatus.Done && Status != TaskItemStatus.Cancelled)
            throw new InvalidOperationException("Can only reopen completed or cancelled tasks");

        Status = TaskItemStatus.Todo;
        CompletedAt = null;
        SetUpdatedAt();

        AddDomainEvent(new TaskStatusChangedEvent(this, TaskItemStatus.Todo));
    }

    public bool IsOverdue()
    {
        return DueDate.HasValue && DueDate.Value < DateTime.UtcNow && Status != TaskItemStatus.Done;
    }
}

