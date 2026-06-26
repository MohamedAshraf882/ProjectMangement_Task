using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProjectManagement.Domain.Entities;

namespace ProjectManagement.Infrastructure.Persistence.Configurations;

public class ProjectTaskConfiguration : IEntityTypeConfiguration<ProjectTask>
{
    public void Configure(EntityTypeBuilder<ProjectTask> builder)
    {
        builder.ToTable("Tasks");
        builder.HasKey(task => task.Id);

        builder.Property(task => task.Title)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(task => task.Description)
            .HasMaxLength(1000);

        builder.Property(task => task.Status)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(task => task.Priority)
            .IsRequired()
            .HasConversion<int>();

        builder.HasIndex(task => new { task.ProjectId, task.UserId });

        builder.HasOne(task => task.CreatedBy)
            .WithMany()
            .HasForeignKey(task => task.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
