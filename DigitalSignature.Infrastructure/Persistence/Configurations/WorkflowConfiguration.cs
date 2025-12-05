using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using DigitalSignature.Domain.Entities;

namespace DigitalSignature.Infrastructure.Persistence.Configurations;

public class WorkflowConfiguration : IEntityTypeConfiguration<Workflow>
{
    public void Configure(EntityTypeBuilder<Workflow> builder)
    {
        builder.ToTable("Workflows");

        builder.HasKey(w => w.Id);

        builder.Property(w => w.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(w => w.Description)
            .HasMaxLength(1000);

        // Indexes
        builder.HasIndex(w => w.DocumentId)
            .HasDatabaseName("IX_Workflows_DocumentId");

        builder.HasIndex(w => w.Status)
            .HasDatabaseName("IX_Workflows_Status");

        // Relationships
        builder.HasMany(w => w.Steps)
            .WithOne(ws => ws.Workflow)
            .HasForeignKey(ws => ws.WorkflowId)
            .OnDelete(DeleteBehavior.Cascade);

        // Soft Delete Filter
        builder.HasQueryFilter(w => !w.IsDeleted);
    }
}