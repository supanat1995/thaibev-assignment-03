

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ThaiBevAssignment.Domain.Entities;

namespace ThaiBevAssignment.Infrastructure.Data.Configurations;

public class TaskListConfiguration : IEntityTypeConfiguration<TaskList>
{
    public void Configure(EntityTypeBuilder<TaskList> builder)
    {
        builder.HasKey(x => x.TaskId);

        builder.Property(t => t.TaskId)
            .ValueGeneratedOnAdd();

        builder.Property(x => x.TaskName)
               .HasMaxLength(200);

        builder.Property(x => x.RequestReason)
               .HasMaxLength(500);

        builder.Property(x => x.Justification)
               .HasMaxLength(500);

        builder.HasOne(x => x.TaskStatus)
               .WithMany(s => s.TaskLists)
               .HasForeignKey(x => x.TaskStatusId)
               .OnDelete(DeleteBehavior.Restrict); 
    }
}