using MediaCore.Domain.Categories;
using MediaCore.Domain.News;
using MediaCore.Domain.Videos;

using Microsoft.EntityFrameworkCore;

namespace MediaCore.Infrastructure.Persistence;

public sealed class ContentDbContext(DbContextOptions<ContentDbContext> options) : DbContext(options)
{
    public DbSet<News> News => Set<News>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Video> Videos => Set<Video>();
    public DbSet<NewsCategory> NewsCategories => Set<NewsCategory>();
    public DbSet<VideoCategory> VideoCategories => Set<VideoCategory>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(ContentDbContext).Assembly,
            type => string.Equals(type.Namespace, "MediaCore.Infrastructure.Persistence.Configurations.Content", StringComparison.Ordinal));
    }
}
