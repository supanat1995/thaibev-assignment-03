
namespace ThaiBevAssignment.Domain.Entities;

public class TaskList : BaseAuditableEntity
{
    public int TaskId { get; set; }

    public string? TaskName { get; set; }

    public string? RequestReason { get; set; }

    public int TaskStatusId { get; set; }

    public string? Justification { get; set; }

    public TaskListStatus? TaskStatus { get; set; }
}
