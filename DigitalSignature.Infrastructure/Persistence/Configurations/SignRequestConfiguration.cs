using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using DigitalSignature.Domain.Entities;

namespace DigitalSignature.Infrastructure.Persistence.Configurations;

public class SignRequestConfiguration : IEntityTypeConfiguration<SignRequest>
{
    public void Configure(EntityTypeBuilder<SignRequest> builder)
    {
        builder.ToTable("SignRequests");

        builder.HasKey(sr => sr.Id);

        // Properties
        builder.Property(sr => sr.SignatureReason)
            .HasMaxLength(500);

        builder.Property(sr => sr.SignatureLocation)
            .HasMaxLength(200);

        builder.Property(sr => sr.SignatureValue)
            .HasColumnType("nvarchar(max)");

        builder.Property(sr => sr.SignatureAlgorithm)
            .HasMaxLength(50);

        builder.Property(sr => sr.SignedDocumentHash)
            .HasMaxLength(128);

        builder.Property(sr => sr.OtpCode)
            .HasMaxLength(10);

        builder.Property(sr => sr.ProviderTransactionId)
            .HasMaxLength(200);

        builder.Property(sr => sr.ProviderResponseJson)
            .HasColumnType("nvarchar(max)");

        builder.Property(sr => sr.RejectionReason)
            .HasMaxLength(1000);

        // Indexes
        builder.HasIndex(sr => sr.DocumentId)
            .HasDatabaseName("IX_SignRequests_DocumentId");

        builder.HasIndex(sr => sr.SignerUserId)
            .HasDatabaseName("IX_SignRequests_SignerUserId");

        builder.HasIndex(sr => sr.Status)
            .HasDatabaseName("IX_SignRequests_Status");

        builder.HasIndex(sr => new { sr.DocumentId, sr.SignatureOrder })
            .HasDatabaseName("IX_SignRequests_DocumentId_SignatureOrder");

        builder.HasIndex(sr => sr.ProviderTransactionId)
            .HasDatabaseName("IX_SignRequests_ProviderTransactionId");

        // ✅ Relationships - Thêm đầy đủ

        // Document → SignRequest (đã định nghĩa ở DocumentConfiguration)
        // Không cần định nghĩa lại ở đây

        // RequestedBy User → SignRequest
        builder.HasOne(sr => sr.RequestedBy)
            .WithMany()
            .HasForeignKey(sr => sr.RequestedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        // Signer User → SignRequest
        builder.HasOne(sr => sr.Signer)
            .WithMany(u => u.SignRequests)
            .HasForeignKey(sr => sr.SignerUserId)
            .OnDelete(DeleteBehavior.Restrict);

        // Certificate → SignRequest
        builder.HasOne(sr => sr.Certificate)
            .WithMany()
            .HasForeignKey(sr => sr.CertificateId)
            .OnDelete(DeleteBehavior.SetNull);

        // SignatureProvider → SignRequest
        builder.HasOne(sr => sr.SignatureProvider)
            .WithMany()
            .HasForeignKey(sr => sr.SignatureProviderId)
            .OnDelete(DeleteBehavior.Restrict);

        // WorkflowStep → SignRequest (đã định nghĩa ở WorkflowStepConfiguration)
        // Không cần định nghĩa lại ở đây

        // Soft Delete Filter
        builder.HasQueryFilter(sr => !sr.IsDeleted);
    }
}