using AutoMapper;
using MediatR;
using TaskManager.Application.Common;
using TaskManager.Application.DTOs;
using TaskManager.Domain.Repositories;

namespace TaskManager.Application.Features.Tasks.Queries.GetTaskById;

public class GetTaskByIdQueryHandler : IRequestHandler<GetTaskByIdQuery, BaseResponse<TaskDto>>
{
    private readonly ITaskRepository _taskRepository;
    private readonly IMapper _mapper;

    public GetTaskByIdQueryHandler(ITaskRepository taskRepository, IMapper mapper)
    {
        _taskRepository = taskRepository;
        _mapper = mapper;
    }

    public async Task<BaseResponse<TaskDto>> Handle(GetTaskByIdQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var task = await _taskRepository.GetByIdAsync(request.Id, cancellationToken);
            if (task == null)
            {
                return BaseResponse<TaskDto>.Failure("Task not found");
            }

            var taskDto = _mapper.Map<TaskDto>(task);
            return BaseResponse<TaskDto>.Success(taskDto);
        }
        catch (Exception ex)
        {
            return BaseResponse<TaskDto>.Failure($"An error occurred while retrieving the task: {ex.Message}");
        }
    }
}

