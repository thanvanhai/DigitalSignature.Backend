using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using DigitalSignature.Domain.Entities;

namespace DigitalSignature.Infrastructure.Persistence.Configurations;

public class DocumentConfiguration : IEntityTypeConfiguration<Document>
{
    public void Configure(EntityTypeBuilder<Document> builder)
    {
        builder.ToTable("Documents");

        builder.HasKey(d => d.Id);

        builder.Property(d => d.FileName)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(d => d.OriginalFileName)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(d => d.FilePath)
            .IsRequired()
            .HasMaxLength(1000);

        builder.Property(d => d.ContentType)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(d => d.FileHash)
            .IsRequired()
            .HasMaxLength(128);

        builder.Property(d => d.FileHashAlgorithm)
            .HasMaxLength(20)
            .HasDefaultValue("SHA256");

        builder.Property(d => d.Title)
            .HasMaxLength(500);

        builder.Property(d => d.Description)
            .HasMaxLength(2000);

        builder.Property(d => d.DocumentType)
            .HasMaxLength(50);

        builder.Property(d => d.DocumentNumber)
            .HasMaxLength(100);

        // Indexes
        builder.HasIndex(d => d.FileHash)
            .HasDatabaseName("IX_Documents_FileHash");

        builder.HasIndex(d => d.Status)
            .HasDatabaseName("IX_Documents_Status");

        builder.HasIndex(d => d.UploadedByUserId)
            .HasDatabaseName("IX_Documents_UploadedByUserId");

        builder.HasIndex(d => d.UploadedAt)
            .HasDatabaseName("IX_Documents_UploadedAt");

        builder.HasIndex(d => d.DocumentNumber)
            .HasDatabaseName("IX_Documents_DocumentNumber");

        // Relationships

        // ✅ Document → SignRequests: RESTRICT (thay vì CASCADE)
        builder.HasOne(d => d.UploadedBy)
            .WithMany(u => u.UploadedDocuments)
            .HasForeignKey(d => d.UploadedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        // ✅ Document → SignRequests: RESTRICT để tránh multiple cascade
        builder.HasMany(d => d.SignRequests)
            .WithOne(sr => sr.Document)
            .HasForeignKey(sr => sr.DocumentId)
            .OnDelete(DeleteBehavior.Restrict); // ← Đổi từ Cascade

        // ✅ Document → Workflows: RESTRICT (hoặc SetNull nếu optional)
        builder.HasMany(d => d.Workflows)
            .WithOne(w => w.Document)
            .HasForeignKey(w => w.DocumentId)
            .OnDelete(DeleteBehavior.Restrict); // ← Đổi từ Cascade

        // Soft Delete Filter
        builder.HasQueryFilter(d => !d.IsDeleted);
    }
}