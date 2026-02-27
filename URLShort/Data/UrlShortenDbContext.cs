using Microsoft.EntityFrameworkCore;
using URLShort.Entities;
using URLShort.Services;

namespace UrlShort.Data;

public class UrlShortenDbContext(DbContextOptions<UrlShortenDbContext> options) : DbContext(options)
{
    public DbSet<ShortenUrl> ShortenUrls { get; set; }

    override protected void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ShortenUrl>(entity =>
        {
            entity.Property(e => e.Code).HasMaxLength(UrlShortenService.NUMBER_CHARACTERS_SHORT_LINK);

            entity.HasIndex(e => e.Code).IsUnique();
        });
    }
}