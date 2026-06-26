using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProjectManagement.Domain.Entities;

namespace ProjectManagement.Infrastructure.Persistence.Configurations;

public class TaskAssigneeConfiguration : IEntityTypeConfiguration<TaskAssignee>
{
    public void Configure(EntityTypeBuilder<TaskAssignee> builder)
    {
        builder.ToTable("TaskAssignees");
        builder.HasKey(assignee => new { assignee.TaskId, assignee.UserId });

        builder.Property(assignee => assignee.CreatedAt)
            .HasDefaultValueSql("GETUTCDATE()");

        builder.HasOne(assignee => assignee.Task)
            .WithMany(task => task.Assignees)
            .HasForeignKey(assignee => assignee.TaskId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(assignee => assignee.User)
            .WithMany(user => user.AssignedTasks)
            .HasForeignKey(assignee => assignee.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
