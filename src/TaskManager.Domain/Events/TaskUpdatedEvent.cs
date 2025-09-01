using TaskManager.Domain.Common;
using TaskManager.Domain.Entities;

namespace TaskManager.Domain.Events;

public class TaskUpdatedEvent : IDomainEvent
{
    public TaskItem Task { get; }
    public string ChangeDescription { get; }
    public DateTime OccurredOn { get; }

    public TaskUpdatedEvent(TaskItem task, string changeDescription)
    {
        Task = task;
        ChangeDescription = changeDescription;
        OccurredOn = DateTime.UtcNow;
    }
}

