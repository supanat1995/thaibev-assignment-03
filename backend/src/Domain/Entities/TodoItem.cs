namespace ThaiBevAssignment.Domain.Entities;

public class TodoItem : BaseAuditableEntity
{
    public int ListId { get; set; }

    public string? Title { get; set; }

    public string? Note { get; set; }


    public DateTime? Reminder { get; set; }

    private bool _done;

    public TodoList List { get; set; } = null!;
}
