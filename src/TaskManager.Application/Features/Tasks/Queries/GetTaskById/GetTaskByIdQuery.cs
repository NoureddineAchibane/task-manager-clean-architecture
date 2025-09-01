using MediatR;
using TaskManager.Application.Common;
using TaskManager.Application.DTOs;

namespace TaskManager.Application.Features.Tasks.Queries.GetTaskById;

public class GetTaskByIdQuery : IRequest<BaseResponse<TaskDto>>
{
    public Guid Id { get; set; }

    public GetTaskByIdQuery(Guid id)
    {
        Id = id;
    }
}

