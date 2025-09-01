using TaskManager.Domain.Common;
using TaskManager.Domain.Entities;

namespace TaskManager.Domain.Events;

public class TaskCreatedEvent : IDomainEvent
{
    public TaskItem Task { get; }
    public DateTime OccurredOn { get; }

    public TaskCreatedEvent(TaskItem task)
    {
        Task = task;
        OccurredOn = DateTime.UtcNow;
    }
}

