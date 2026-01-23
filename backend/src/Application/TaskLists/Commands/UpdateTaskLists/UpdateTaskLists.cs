


using ThaiBevAssignment.Application.Common.Interfaces;
using ThaiBevAssignment.Application.Common.Models;
using ThaiBevAssignment.Domain.Entities;

namespace ThaiBevAssignment.Application.TaskLists.Commands.UpdateTaskLists;

public record UpdateTaskListsCommand : IRequest<Result>
{
    public List<UpdateTaskListItemDto> TaskItems { get; init; } = new();
}

public class UpdateTaskListsCommandHandler : IRequestHandler<UpdateTaskListsCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public UpdateTaskListsCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result> Handle(UpdateTaskListsCommand request, CancellationToken cancellationToken)
    {
        var ids = request.TaskItems.Select(x => x.TaskId).ToList();

        List<TaskList>? tasks = await _context.TaskLists
            .Where(x => ids.Contains(x.TaskId))
            .ToListAsync(cancellationToken);

        if (tasks.Count != ids.Count)
            throw new NotFoundException(nameof(TaskList), $"TaskId: {string.Join(", ", ids)}");

        var taskMap = tasks.ToDictionary(x => x.TaskId);

        foreach (var item in request.TaskItems)
        {
            taskMap[item.TaskId].TaskStatusId = item.TaskStatusId;
        }

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}

