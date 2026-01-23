namespace ThaiBevAssignment.Domain.Entities;

public class TaskListStatus : BaseAuditableEntity
{
    public int TaskStatusId { get; set; } // e.g., 1=รออนุมัติ, 2=อนุมัติ, 3=ไม่อนุมัติ
    public string? TaskStatusDes { get; set; }

    public ICollection<TaskList> TaskLists { get; set; } = new List<TaskList>();
}
