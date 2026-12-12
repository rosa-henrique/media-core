using MediaCore.Domain.Categories;
using MediaCore.Domain.News;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MediaCore.Infrastructure.Persistence.Configurations.Content;

internal sealed class NewsCategoryConfiguration : IEntityTypeConfiguration<NewsCategory>
{
    public void Configure(EntityTypeBuilder<NewsCategory> builder)
    {
        builder.ToTable("news_categories");
        builder.HasKey(category => new { category.NewsId, category.CategoryId });
        builder.Property(category => category.NewsId).HasColumnName("news_id");
        builder.Property(category => category.CategoryId).HasColumnName("category_id");
        builder.HasOne<Category>()
            .WithMany()
            .HasForeignKey(category => category.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
