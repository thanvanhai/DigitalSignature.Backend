using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using DigitalSignature.Domain.Entities;

namespace DigitalSignature.Infrastructure.Persistence.Configurations;

public class UserCertificateConfiguration : IEntityTypeConfiguration<UserCertificate>
{
    public void Configure(EntityTypeBuilder<UserCertificate> builder)
    {
        builder.ToTable("UserCertificates");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.CertificateName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(c => c.SerialNumber)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(c => c.Issuer)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(c => c.Subject)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(c => c.Thumbprint)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(c => c.CertificateData)
            .HasColumnType("nvarchar(max)"); // Base64 string

        builder.Property(c => c.PublicKey)
            .HasColumnType("nvarchar(max)");

        builder.Property(c => c.KeyUsage)
            .HasColumnType("nvarchar(max)"); // JSON

        builder.Property(c => c.ExtendedKeyUsage)
            .HasColumnType("nvarchar(max)");

        // Indexes
        builder.HasIndex(c => c.SerialNumber)
            .HasDatabaseName("IX_UserCertificates_SerialNumber");

        builder.HasIndex(c => c.Thumbprint)
            .HasDatabaseName("IX_UserCertificates_Thumbprint");

        builder.HasIndex(c => new { c.UserId, c.IsDefault })
            .HasDatabaseName("IX_UserCertificates_UserId_IsDefault");

        // Relationships
        builder.HasMany(c => c.SignRequests)
            .WithOne(sr => sr.Certificate)
            .HasForeignKey(sr => sr.CertificateId)
            .OnDelete(DeleteBehavior.SetNull);

        // Soft Delete Filter
        builder.HasQueryFilter(c => !c.IsDeleted);
    }
}