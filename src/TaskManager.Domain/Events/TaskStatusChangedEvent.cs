using TaskManager.Domain.Common;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Enums;

namespace TaskManager.Domain.Events;

public class TaskStatusChangedEvent : IDomainEvent
{
    public TaskItem Task { get; }
    public TaskItemStatus NewStatus { get; }
    public DateTime OccurredOn { get; }

    public TaskStatusChangedEvent(TaskItem task, TaskItemStatus newStatus)
    {
        Task = task;
        NewStatus = newStatus;
        OccurredOn = DateTime.UtcNow;
    }
}

