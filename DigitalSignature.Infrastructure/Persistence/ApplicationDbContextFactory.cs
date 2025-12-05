using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace DigitalSignature.Infrastructure.Persistence;

/// <summary>
/// Factory for creating DbContext at design time (migrations, scaffolding)
/// This is only used by EF Core tools, not at runtime
/// </summary>
public class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        // Tìm đường dẫn đến API project để đọc appsettings.json
        var basePath = Path.Combine(Directory.GetCurrentDirectory(), "../DigitalSignature.API");

        // Fallback: Nếu đang ở thư mục solution root
        if (!Directory.Exists(basePath))
        {
            basePath = Path.Combine(Directory.GetCurrentDirectory(), "src/DigitalSignature.API");
        }

        // Fallback: Nếu đang ở thư mục src
        if (!Directory.Exists(basePath))
        {
            basePath = Path.Combine(Directory.GetCurrentDirectory(), "DigitalSignature.API");
        }

        Console.WriteLine($"[Design Time] Loading configuration from: {basePath}");

        var configuration = new ConfigurationBuilder()
            .SetBasePath(basePath)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
            .AddJsonFile("appsettings.Development.json", optional: true)
            .Build();

        var connectionString = configuration.GetConnectionString("DefaultConnection");

        if (string.IsNullOrEmpty(connectionString))
        {
            throw new InvalidOperationException(
                $"Connection string 'DefaultConnection' not found in appsettings.json at path: {basePath}");
        }

        var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();

        optionsBuilder.UseSqlServer(
            connectionString,
            b => b.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName)
        );

        // ⚠️ Không thêm interceptors ở đây vì chúng cần IHttpContextAccessor
        // Interceptors chỉ hoạt động ở runtime, không phải design time

        return new ApplicationDbContext(optionsBuilder.Options);
    }
}