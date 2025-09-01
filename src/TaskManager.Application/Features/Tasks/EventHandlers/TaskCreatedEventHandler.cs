using MediatR;
using Microsoft.Extensions.Logging;
using TaskManager.Domain.Events;

namespace TaskManager.Application.Features.Tasks.EventHandlers;

public class TaskCreatedEventHandler : INotificationHandler<TaskCreatedEvent>
{
    private readonly ILogger<TaskCreatedEventHandler> _logger;

    public TaskCreatedEventHandler(ILogger<TaskCreatedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(TaskCreatedEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Task created: {TaskId} - {TaskTitle}", 
            notification.Task.Id, 
            notification.Task.Title);

        // Here you could add additional logic like:
        // - Sending notifications
        // - Updating statistics
        // - Triggering other business processes

        return Task.CompletedTask;
    }
}

