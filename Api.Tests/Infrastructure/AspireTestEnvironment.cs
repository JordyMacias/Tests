using Api.Tests.Infrastructure;

[SetUpFixture]
public class AspireTestEnvironment
{
    public static ApiWebApplicationFactory Factory { get; private set; } = null!;

    public static string ConnectionString { get; private set; } = null!;

    [OneTimeSetUp]
    public async Task RunBeforeAnyTests()
    {
        ConnectionString = "Data Source=:memory:";

        try
        {
            Factory = new ApiWebApplicationFactory();
            await Factory.InitializeAsync();
            await Factory.RecreateDatabaseAsync();

            Console.WriteLine("Test environment initialized successfully");
            Console.WriteLine($"  ConnectionString: {ConnectionString}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("CRITICAL: Failed to initialize test environment");
            Console.WriteLine($"  ConnectionString: {ConnectionString}");
            Console.WriteLine($"  Error: {ex.GetType().Name}: {ex.Message}");
            Console.WriteLine($"  StackTrace: {ex.StackTrace}");

            throw new InvalidOperationException(
                $"Failed to initialize test environment with connection string '{ConnectionString}'. Error: {ex.Message}",
                ex
            );
        }
    }

    public static async Task ResetDatabaseAsync()
    {
        if (Factory is not null)
            await Factory.RecreateDatabaseAsync();
    }

    [OneTimeTearDown]
    public async Task RunAfterAllTests()
    {
        if (Factory is not null)
            await Factory.DisposeAsync();
    }
}
