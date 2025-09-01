using AutoMapper;
using MediatR;
using TaskManager.Application.Common;
using TaskManager.Application.DTOs;
using TaskManager.Domain.Enums;
using TaskManager.Domain.Repositories;

namespace TaskManager.Application.Features.Tasks.Commands.UpdateTaskStatus;

public class UpdateTaskStatusCommandHandler : IRequestHandler<UpdateTaskStatusCommand, BaseResponse<TaskDto>>
{
    private readonly ITaskRepository _taskRepository;
    private readonly IMapper _mapper;

    public UpdateTaskStatusCommandHandler(ITaskRepository taskRepository, IMapper mapper)
    {
        _taskRepository = taskRepository;
        _mapper = mapper;
    }

    public async Task<BaseResponse<TaskDto>> Handle(UpdateTaskStatusCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var task = await _taskRepository.GetByIdAsync(request.Id, cancellationToken);
            if (task == null)
            {
                return BaseResponse<TaskDto>.Failure("Task not found");
            }

            switch (request.Status)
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
                case TaskItemStatus.Todo:
                    task.Reopen();
                    break;
                default:
                    return BaseResponse<TaskDto>.Failure("Invalid status");
            }

            await _taskRepository.UpdateAsync(task, cancellationToken);
            var taskDto = _mapper.Map<TaskDto>(task);

            return BaseResponse<TaskDto>.Success(taskDto);
        }
        catch (InvalidOperationException ex)
        {
            return BaseResponse<TaskDto>.Failure(ex.Message);
        }
        catch (Exception ex)
        {
            return BaseResponse<TaskDto>.Failure($"An error occurred while updating the task status: {ex.Message}");
        }
    }
}

