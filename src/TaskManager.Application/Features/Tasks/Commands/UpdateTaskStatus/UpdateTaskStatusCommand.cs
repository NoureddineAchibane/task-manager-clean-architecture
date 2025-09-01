using MediatR;
using TaskManager.Application.Common;
using TaskManager.Application.DTOs;
using TaskManager.Domain.Enums;

namespace TaskManager.Application.Features.Tasks.Commands.UpdateTaskStatus;

public class UpdateTaskStatusCommand : IRequest<BaseResponse<TaskDto>>
{
    public Guid Id { get; set; }
    public TaskItemStatus Status { get; set; }
}

