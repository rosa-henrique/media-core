using MediaCore.Domain.News;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MediaCore.Infrastructure.Persistence.Configurations.Content;

internal sealed class NewsConfiguration : IEntityTypeConfiguration<News>
{
    public void Configure(EntityTypeBuilder<News> builder)
    {
        builder.ToTable("news");
        builder.HasKey(news => news.Id);
        builder.Property(news => news.Id).HasColumnName("id");
        builder.Property(news => news.Title).HasColumnName("title").HasMaxLength(200).IsRequired();
        builder.Property(news => news.Content).HasColumnName("content").HasColumnType("nvarchar(max)").IsRequired();
        builder.Property(news => news.CreatedAt).HasColumnName("created_at").IsRequired();

        builder.HasMany(news => news.Categories)
            .WithOne()
            .HasForeignKey(category => category.NewsId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(news => news.Categories)
            .HasField("_categories")
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
