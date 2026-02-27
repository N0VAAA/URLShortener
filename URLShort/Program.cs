using Microsoft.EntityFrameworkCore;
using UrlShort.Data;
using UrlShort.Models;
using URLShort.Entities;
using URLShort.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<UrlShortenDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<UrlShortenService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

    app.ApplyMigrations();
}

app.MapPost("api/shorten", async (
    ShortenUrlRequest request,
    UrlShortenService urlShortenService,
    UrlShortenDbContext dbContext,
    HttpContext httpContext) =>
{
    if (!Uri.TryCreate(request.Url, UriKind.Absolute, out _))
    {
        return Results.BadRequest("Invalid URL.");
    }
    var code = await urlShortenService.GenerateUniqueCode();

    var shortenedUrl = new ShortenUrl
    {
        Id = Guid.NewGuid(),
        LongUrl = request.Url,
        Code = code,
        ShortUrl = $"{httpContext.Request.Scheme}://{httpContext.Request.Host}/api/{code}",
        CreatedOnUtc = DateTime.UtcNow
    };

    dbContext.ShortenUrls.Add(shortenedUrl);
    await dbContext.SaveChangesAsync();

    return Results.Ok(shortenedUrl.ShortUrl);
});

app.MapGet("api/{code}", async (string code, UrlShortenDbContext dbContext) =>
{
    var shortenUrl = await dbContext.ShortenUrls.FirstOrDefaultAsync(s => s.Code == code);
    if (shortenUrl is null)
    {
        return Results.NotFound("Short URL not found.");
    }

    return Results.Redirect(shortenUrl.LongUrl);
});

app.UseHttpsRedirection();


app.Run();


