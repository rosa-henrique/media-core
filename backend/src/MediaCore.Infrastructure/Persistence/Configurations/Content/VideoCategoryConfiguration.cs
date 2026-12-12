using MediaCore.Domain.Categories;
using MediaCore.Domain.Videos;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MediaCore.Infrastructure.Persistence.Configurations.Content;

internal sealed class VideoCategoryConfiguration : IEntityTypeConfiguration<VideoCategory>
{
    public void Configure(EntityTypeBuilder<VideoCategory> builder)
    {
        builder.ToTable("video_categories");
        builder.HasKey(category => new { category.VideoId, category.CategoryId });
        builder.Property(category => category.VideoId).HasColumnName("video_id");
        builder.Property(category => category.CategoryId).HasColumnName("category_id");
        builder.HasOne<Category>()
            .WithMany()
            .HasForeignKey(category => category.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
