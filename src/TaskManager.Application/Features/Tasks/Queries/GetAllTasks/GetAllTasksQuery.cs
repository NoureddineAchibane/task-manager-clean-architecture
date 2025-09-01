using MediatR;
using TaskManager.Application.Common;
using TaskManager.Application.DTOs;

namespace TaskManager.Application.Features.Tasks.Queries.GetAllTasks;

public class GetAllTasksQuery : IRequest<BaseResponse<IEnumerable<TaskDto>>>
{
}

