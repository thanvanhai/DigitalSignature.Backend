using Microsoft.EntityFrameworkCore;
using DigitalSignature.Domain.Entities;
using System.Reflection;
using DigitalSignature.Domain.Entities.Base;

namespace DigitalSignature.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    // DbSets
    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<UserCertificate> UserCertificates => Set<UserCertificate>();
    public DbSet<Document> Documents => Set<Document>();
    public DbSet<SignRequest> SignRequests => Set<SignRequest>();
    public DbSet<SignatureProvider> SignatureProviders => Set<SignatureProvider>();
    public DbSet<Workflow> Workflows => Set<Workflow>();
    public DbSet<WorkflowStep> WorkflowSteps => Set<WorkflowStep>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Apply all configurations from current assembly
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        // Apply seed data
        SeedData(modelBuilder);
    }

    private void SeedData(ModelBuilder modelBuilder)
    {
        // Seed Roles
        var adminRoleId = Guid.Parse("a1111111-1111-1111-1111-111111111111");
        var managerRoleId = Guid.Parse("a2222222-2222-2222-2222-222222222222");
        var userRoleId = Guid.Parse("a3333333-3333-3333-3333-333333333333");

        modelBuilder.Entity<Role>().HasData(
            new Role
            {
                Id = adminRoleId,
                Name = "Admin",
                NormalizedName = "ADMIN",
                Description = "System Administrator - Full access",
                Permissions = "[\"*\"]", // All permissions
                CreatedAt = DateTime.UtcNow
            },
            new Role
            {
                Id = managerRoleId,
                Name = "Manager",
                NormalizedName = "MANAGER",
                Description = "Document Manager - Can manage documents and workflows",
                Permissions = "[\"document:*\",\"workflow:*\",\"user:read\"]",
                CreatedAt = DateTime.UtcNow
            },
            new Role
            {
                Id = userRoleId,
                Name = "User",
                NormalizedName = "USER",
                Description = "Regular User - Can sign documents",
                Permissions = "[\"document:read\",\"document:sign\",\"signrequest:read\"]",
                CreatedAt = DateTime.UtcNow
            }
        );

        // Seed Signature Providers
        modelBuilder.Entity<SignatureProvider>().HasData(
            new SignatureProvider
            {
                Id = Guid.Parse("b1111111-1111-1111-1111-111111111111"),
                Name = "MISA CA",
                Code = "MISA",
                Type = Domain.Enums.ProviderType.MISA,
                ApiBaseUrl = "https://api.misa.com.vn",
                Description = "MISA Certificate Authority - Digital Signature Provider",
                IsActive = true,
                IsDefault = true,
                SupportsRemoteSigning = true,
                SupportsLocalSigning = false,
                SupportsTimestamp = true,
                SupportsOtp = true,
                ContactEmail = "support@misa.com.vn",
                ContactPhone = "1900-9000",
                WebsiteUrl = "https://misa.com.vn",
                CreatedAt = DateTime.UtcNow
            },
            new SignatureProvider
            {
                Id = Guid.Parse("b2222222-2222-2222-2222-222222222222"),
                Name = "VNPT CA",
                Code = "VNPT",
                Type = Domain.Enums.ProviderType.VNPT,
                ApiBaseUrl = "https://api.vnptca.vn",
                Description = "VNPT Certificate Authority",
                IsActive = true,
                IsDefault = false,
                SupportsRemoteSigning = true,
                SupportsLocalSigning = true,
                SupportsTimestamp = true,
                SupportsOtp = true,
                ContactEmail = "support@vnptca.vn",
                ContactPhone = "1900-0000",
                WebsiteUrl = "https://vnptca.vn",
                CreatedAt = DateTime.UtcNow
            },
            new SignatureProvider
            {
                Id = Guid.Parse("b3333333-3333-3333-3333-333333333333"),
                Name = "Viettel CA",
                Code = "VIETTEL",
                Type = Domain.Enums.ProviderType.Viettel,
                ApiBaseUrl = "https://api.viettelca.vn",
                Description = "Viettel Certificate Authority",
                IsActive = true,
                IsDefault = false,
                SupportsRemoteSigning = true,
                SupportsLocalSigning = true,
                SupportsTimestamp = true,
                SupportsOtp = true,
                ContactEmail = "support@viettelca.vn",
                ContactPhone = "1900-8000",
                WebsiteUrl = "https://viettelca.vn",
                CreatedAt = DateTime.UtcNow
            }
        );
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        // Update timestamps before saving
        var entries = ChangeTracker.Entries()
            .Where(e => e.Entity is BaseEntity &&
                       (e.State == EntityState.Added || e.State == EntityState.Modified));

        foreach (var entityEntry in entries)
        {
            var entity = (BaseEntity)entityEntry.Entity;

            if (entityEntry.State == EntityState.Added)
            {
                entity.CreatedAt = DateTime.UtcNow;
            }
            else if (entityEntry.State == EntityState.Modified)
            {
                entity.UpdatedAt = DateTime.UtcNow;
            }
        }

        return await base.SaveChangesAsync(cancellationToken);
    }
}