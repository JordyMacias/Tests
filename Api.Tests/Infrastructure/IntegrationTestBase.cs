using Microsoft.Extensions.DependencyInjection;

namespace Api.Tests.Infrastructure;

public abstract class IntegrationTestBase
{
    [SetUp]
    public async Task ResetDatabaseBeforeEachTest()
    {
        try
        {
            if (AspireTestEnvironment.Factory == null)
                throw new InvalidOperationException("AspireTestEnvironment.Factory is null - SetUpFixture may not have run");
                
            await AspireTestEnvironment.ResetDatabaseAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"✗ SetUp failed: {ex.GetType().Name}: {ex.Message}");
            throw;
        }
    }

    protected static IServiceScope CreateScope()
    {
        if (AspireTestEnvironment.Factory == null)
            throw new InvalidOperationException("AspireTestEnvironment.Factory is null - SetUpFixture may not have run");
        return AspireTestEnvironment.Factory.Services.CreateScope();
    }

    protected static HttpClient CreateClient()
    {
        if (AspireTestEnvironment.Factory == null)
            throw new InvalidOperationException("AspireTestEnvironment.Factory is null - SetUpFixture may not have run");
        return AspireTestEnvironment.Factory.CreateClient();
    }
}
