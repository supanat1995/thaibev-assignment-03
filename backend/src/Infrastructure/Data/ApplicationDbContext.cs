using System.Reflection;
using ThaiBevAssignment.Application.Common.Interfaces;
using ThaiBevAssignment.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ThaiBevAssignment.Infrastructure.Data;

public class ApplicationDbContext : DbContext, IApplicationDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<TaskList> TaskLists => Set<TaskList>();

    public DbSet<TaskListStatus> TaskListStatuses => Set<TaskListStatus>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}
