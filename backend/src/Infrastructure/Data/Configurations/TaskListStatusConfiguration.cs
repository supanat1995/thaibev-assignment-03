

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ThaiBevAssignment.Domain.Entities;

namespace ThaiBevAssignment.Infrastructure.Data.Configurations;

public class TaskListStatusConfiguration : IEntityTypeConfiguration<TaskListStatus>
{
    public void Configure(EntityTypeBuilder<TaskListStatus> builder)
    {
        builder.HasKey(x => x.TaskStatusId);

        builder.Property(x => x.TaskStatusId)
               .ValueGeneratedNever();

        builder.Property(x => x.TaskStatusDes)
               .IsRequired()
               .HasMaxLength(50);
    }
}