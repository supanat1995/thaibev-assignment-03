using ThaiBevAssignment.Domain.Entities;

namespace ThaiBevAssignment.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<TaskList> TaskLists { get; }

    DbSet<TaskListStatus> TaskListStatuses { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
