using AutoMapper;
using MediatR;
using TaskManager.Application.Common;
using TaskManager.Application.DTOs;
using TaskManager.Domain.Repositories;

namespace TaskManager.Application.Features.Tasks.Commands.UpdateTask;

public class UpdateTaskCommandHandler : IRequestHandler<UpdateTaskCommand, BaseResponse<TaskDto>>
{
    private readonly ITaskRepository _taskRepository;
    private readonly IMapper _mapper;

    public UpdateTaskCommandHandler(ITaskRepository taskRepository, IMapper mapper)
    {
        _taskRepository = taskRepository;
        _mapper = mapper;
    }

    public async Task<BaseResponse<TaskDto>> Handle(UpdateTaskCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var task = await _taskRepository.GetByIdAsync(request.Id, cancellationToken);
            if (task == null)
            {
                return BaseResponse<TaskDto>.Failure("Task not found");
            }

            task.UpdateTitle(request.Title);
            task.UpdateDescription(request.Description);
            task.UpdatePriority(request.Priority);
            task.UpdateDueDate(request.DueDate);

            await _taskRepository.UpdateAsync(task, cancellationToken);
            var taskDto = _mapper.Map<TaskDto>(task);

            return BaseResponse<TaskDto>.Success(taskDto);
        }
        catch (ArgumentException ex)
        {
            return BaseResponse<TaskDto>.Failure(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return BaseResponse<TaskDto>.Failure(ex.Message);
        }
        catch (Exception ex)
        {
            return BaseResponse<TaskDto>.Failure($"An error occurred while updating the task: {ex.Message}");
        }
    }
}

