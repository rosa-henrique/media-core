using MediaCore.Domain.News;

using Microsoft.EntityFrameworkCore;

namespace MediaCore.Infrastructure.Persistence;

public sealed class MediaCoreDbContext(DbContextOptions<MediaCoreDbContext> options) : DbContext(options)
{
    public DbSet<News> News => Set<News>();
    public DbSet<NewsCategory> NewsCategories => Set<NewsCategory>();
}
