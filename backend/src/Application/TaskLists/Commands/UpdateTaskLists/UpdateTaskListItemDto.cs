

namespace ThaiBevAssignment.Application.TaskLists.Commands.UpdateTaskLists;

public record UpdateTaskListItemDto
{
    public int TaskId { get; init; }
    public int TaskStatusId { get; init; }
}

