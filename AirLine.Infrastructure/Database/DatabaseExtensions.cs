namespace AirLine.Infrastructure.Database;
using Microsoft.Extensions.DependencyInjection;

public static class DatabaseExtensions
{
    public static async Task InitializeDatabaseAsync(this IServiceProvider services)
    {
        using var scope = services.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<AppDbContext>();

        var initializer = new DbInitializer();
        await initializer.SeedAsync(context);
    }
}