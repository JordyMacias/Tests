using Api.Infrastructure.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Api.Tests.Infrastructure;

public sealed class ApiWebApplicationFactory : IAsyncDisposable
{
    private readonly SqliteConnection _sqliteConnection = new("Data Source=:memory:");
    private HttpClient? _httpClient;
    private WebApplicationFactory<Program>? _factory;

    public IServiceProvider Services =>
        _factory?.Services ?? throw new InvalidOperationException("Factory not initialized");

    public async Task InitializeAsync()
    {
        try
        {
            await _sqliteConnection.OpenAsync();

            Console.WriteLine("  [Factory] Creating WebApplicationFactory<Program>...");
            _factory = new WebApplicationFactory<Program>()
                .WithWebHostBuilder(builder =>
                {
                    builder.UseEnvironment("Testing");
                    builder.ConfigureServices(services =>
                    {
                        for (var i = services.Count - 1; i >= 0; i--)
                        {
                            var serviceType = services[i].ServiceType;
                            if (serviceType == typeof(ApplicationDbContext) ||
                                serviceType == typeof(DbContextOptions<ApplicationDbContext>) ||
                                serviceType.FullName?.Contains(nameof(ApplicationDbContext), StringComparison.Ordinal) == true)
                            {
                                services.RemoveAt(i);
                            }
                        }

                        services.AddDbContext<ApplicationDbContext>(options =>
                            options.UseSqlite(_sqliteConnection));
                    });
                });

            Console.WriteLine("  [Factory] Creating HttpClient...");
            _httpClient = _factory.CreateClient();

            Console.WriteLine("  [Factory] Initializing database...");
            await RecreateDatabaseAsync();

            Console.WriteLine("  [Factory] Initialization complete");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"  [Factory] Initialization failed: {ex.GetType().Name}");
            Console.WriteLine($"  [Factory] Message: {ex.Message}");
            throw;
        }
    }

    public HttpClient CreateClient() =>
        _httpClient ?? throw new InvalidOperationException("Factory not initialized");

    public async Task RecreateDatabaseAsync()
    {
        try
        {
            Console.WriteLine("  [Factory] Deleting existing database...");
            using (var scope = Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                await db.Database.EnsureDeletedAsync();
            }

            Console.WriteLine("  [Factory] Creating new database...");
            using (var scope = Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                await db.Database.EnsureCreatedAsync();
            }

            Console.WriteLine("  [Factory] Database recreated");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"  [Factory] Database recreation failed: {ex.GetType().Name}");
            Console.WriteLine($"  [Factory] Message: {ex.Message}");
            throw;
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_factory != null)
            await _factory.DisposeAsync();

        _httpClient?.Dispose();
        await _sqliteConnection.DisposeAsync();
    }
}
