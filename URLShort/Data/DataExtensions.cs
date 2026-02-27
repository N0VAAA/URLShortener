using Microsoft.EntityFrameworkCore;

namespace UrlShort.Data;

public static class DataExtensions
{
    public static void ApplyMigrations(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<UrlShortenDbContext>();
        dbContext.Database.Migrate();
    }
}