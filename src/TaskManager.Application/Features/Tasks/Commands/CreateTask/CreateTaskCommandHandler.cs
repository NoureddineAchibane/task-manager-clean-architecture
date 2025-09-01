using AutoMapper;
using MediatR;
using TaskManager.Application.Common;
using TaskManager.Application.DTOs;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Repositories;

namespace TaskManager.Application.Features.Tasks.Commands.CreateTask;

public class CreateTaskCommandHandler : IRequestHandler<CreateTaskCommand, BaseResponse<TaskDto>>
{
    private readonly ITaskRepository _taskRepository;
    private readonly IMapper _mapper;

    public CreateTaskCommandHandler(ITaskRepository taskRepository, IMapper mapper)
    {
        _taskRepository = taskRepository;
        _mapper = mapper;
    }

    public async Task<BaseResponse<TaskDto>> Handle(CreateTaskCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var task = new TaskItem(
                request.Title,
                request.Description,
                request.Priority,
                request.DueDate);

            var createdTask = await _taskRepository.AddAsync(task, cancellationToken);
            var taskDto = _mapper.Map<TaskDto>(createdTask);

            return BaseResponse<TaskDto>.Success(taskDto);
        }
        catch (ArgumentException ex)
        {
            return BaseResponse<TaskDto>.Failure(ex.Message);
        }
        catch (Exception ex)
        {
            return BaseResponse<TaskDto>.Failure($"An error occurred while creating the task: {ex.Message}");
        }
    }
}

