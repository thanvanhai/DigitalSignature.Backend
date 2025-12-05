// ============================================
// DependencyInjection.cs
// Path: Infrastructure/DependencyInjection.cs
// Register all Infrastructure services
// ============================================
using DigitalSignature.Application.Common.Interfaces;
using DigitalSignature.Domain.Interfaces;
using DigitalSignature.Domain.Interfaces.Repositories;
using DigitalSignature.Infrastructure.FileStorage;
using DigitalSignature.Infrastructure.Identity;
using DigitalSignature.Infrastructure.Notifications;
using DigitalSignature.Infrastructure.Persistence;
using DigitalSignature.Infrastructure.Repositories;
using DigitalSignature.Infrastructure.Services;
using DigitalSignature.Infrastructure.SignatureProviders;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace DigitalSignature.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Database
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection"),
                b => b.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName)));

        // Repositories
        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        services.AddScoped<IDocumentRepository, DocumentRepository>();
        services.AddScoped<ISignRequestRepository, SignRequestRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ISignatureProviderRepository, SignatureProviderRepository>();

        // Services
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<IFileStorageService, LocalFileStorageService>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddSingleton<IDateTime, DateTimeService>();

        // Signature Providers
        services.AddScoped<ISignatureProviderFactory, SignatureProviderFactory>();
        services.AddScoped<MisaSignProvider>();
        services.AddScoped<VnptSignProvider>();
        services.AddScoped<ViettelSignProvider>();

        // HTTP Context Accessor
        services.AddHttpContextAccessor();

        return services;
    }
}