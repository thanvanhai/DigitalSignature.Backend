using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using DigitalSignature.Domain.Entities;

namespace DigitalSignature.Infrastructure.Persistence.Configurations;

public class WorkflowStepConfiguration : IEntityTypeConfiguration<WorkflowStep>
{
    public void Configure(EntityTypeBuilder<WorkflowStep> builder)
    {
        builder.ToTable("WorkflowSteps");

        builder.HasKey(ws => ws.Id);

        builder.Property(ws => ws.StepName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(ws => ws.StepDescription)
            .HasMaxLength(1000);

        builder.Property(ws => ws.ActionTaken)
            .HasMaxLength(100);

        builder.Property(ws => ws.Comments)
            .HasMaxLength(2000);

        // Indexes
        builder.HasIndex(ws => ws.WorkflowId)
            .HasDatabaseName("IX_WorkflowSteps_WorkflowId");

        builder.HasIndex(ws => new { ws.WorkflowId, ws.StepOrder })
            .HasDatabaseName("IX_WorkflowSteps_WorkflowId_StepOrder");

        builder.HasIndex(ws => ws.AssignedToUserId)
            .HasDatabaseName("IX_WorkflowSteps_AssignedToUserId");

        builder.HasIndex(ws => ws.Status)
            .HasDatabaseName("IX_WorkflowSteps_Status");

        // Relationships
        builder.HasOne(ws => ws.AssignedToUser)
            .WithMany()
            .HasForeignKey(ws => ws.AssignedToUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(ws => ws.AssignedRole)
            .WithMany()
            .HasForeignKey(ws => ws.AssignedRoleId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(ws => ws.SignRequests)
            .WithOne(sr => sr.WorkflowStep)
            .HasForeignKey(sr => sr.WorkflowStepId)
            .OnDelete(DeleteBehavior.SetNull);

        // Soft Delete Filter
        builder.HasQueryFilter(ws => !ws.IsDeleted);
    }
}