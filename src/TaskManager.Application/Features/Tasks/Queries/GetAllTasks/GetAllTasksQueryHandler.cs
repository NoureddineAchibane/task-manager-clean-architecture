using AutoMapper;
using MediatR;
using TaskManager.Application.Common;
using TaskManager.Application.DTOs;
using TaskManager.Domain.Repositories;

namespace TaskManager.Application.Features.Tasks.Queries.GetAllTasks;

public class GetAllTasksQueryHandler : IRequestHandler<GetAllTasksQuery, BaseResponse<IEnumerable<TaskDto>>>
{
    private readonly ITaskRepository _taskRepository;
    private readonly IMapper _mapper;

    public GetAllTasksQueryHandler(ITaskRepository taskRepository, IMapper mapper)
    {
        _taskRepository = taskRepository;
        _mapper = mapper;
    }

    public async Task<BaseResponse<IEnumerable<TaskDto>>> Handle(GetAllTasksQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var tasks = await _taskRepository.GetAllAsync(cancellationToken);
            var taskDtos = _mapper.Map<IEnumerable<TaskDto>>(tasks);

            return BaseResponse<IEnumerable<TaskDto>>.Success(taskDtos);
        }
        catch (Exception ex)
        {
            return BaseResponse<IEnumerable<TaskDto>>.Failure($"An error occurred while retrieving tasks: {ex.Message}");
        }
    }
}

