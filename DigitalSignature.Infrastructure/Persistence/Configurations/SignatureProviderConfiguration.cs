using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using DigitalSignature.Domain.Entities;

namespace DigitalSignature.Infrastructure.Persistence.Configurations;

public class SignatureProviderConfiguration : IEntityTypeConfiguration<SignatureProvider>
{
    public void Configure(EntityTypeBuilder<SignatureProvider> builder)
    {
        builder.ToTable("SignatureProviders");

        builder.HasKey(sp => sp.Id);

        builder.Property(sp => sp.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(sp => sp.Code)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(sp => sp.ApiBaseUrl)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(sp => sp.ApiKey)
            .HasMaxLength(500);

        builder.Property(sp => sp.ApiSecret)
            .HasMaxLength(500);

        builder.Property(sp => sp.ClientId)
            .HasMaxLength(200);

        builder.Property(sp => sp.ClientSecret)
            .HasMaxLength(500);

        builder.Property(sp => sp.ConfigurationJson)
            .HasColumnType("nvarchar(max)");

        builder.Property(sp => sp.Description)
            .HasMaxLength(1000);

        builder.Property(sp => sp.ContactEmail)
            .HasMaxLength(100);

        builder.Property(sp => sp.ContactPhone)
            .HasMaxLength(20);

        builder.Property(sp => sp.WebsiteUrl)
            .HasMaxLength(500);

        // Indexes
        builder.HasIndex(sp => sp.Code)
            .IsUnique()
            .HasDatabaseName("IX_SignatureProviders_Code");

        builder.HasIndex(sp => sp.IsActive)
            .HasDatabaseName("IX_SignatureProviders_IsActive");

        // Relationships
        builder.HasMany(sp => sp.SignRequests)
            .WithOne(sr => sr.SignatureProvider)
            .HasForeignKey(sr => sr.SignatureProviderId)
            .OnDelete(DeleteBehavior.Restrict);

        // Soft Delete Filter
        builder.HasQueryFilter(sp => !sp.IsDeleted);
    }
}