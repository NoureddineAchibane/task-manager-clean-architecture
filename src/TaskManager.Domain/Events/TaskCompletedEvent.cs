using TaskManager.Domain.Common;
using TaskManager.Domain.Entities;

namespace TaskManager.Domain.Events;

public class TaskCompletedEvent : IDomainEvent
{
    public TaskItem Task { get; }
    public DateTime OccurredOn { get; }

    public TaskCompletedEvent(TaskItem task)
    {
        Task = task;
        OccurredOn = DateTime.UtcNow;
    }
}

