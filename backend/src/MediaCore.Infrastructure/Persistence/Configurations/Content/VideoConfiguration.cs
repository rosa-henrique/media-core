using MediaCore.Domain.Videos;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MediaCore.Infrastructure.Persistence.Configurations.Content;

internal sealed class VideoConfiguration : IEntityTypeConfiguration<Video>
{
    public void Configure(EntityTypeBuilder<Video> builder)
    {
        builder.ToTable("videos");
        builder.HasKey(video => video.Id);
        builder.Property(video => video.Id).HasColumnName("id");
        builder.Property(video => video.Title).HasColumnName("title").HasMaxLength(200).IsRequired();
        builder.Property(video => video.Description).HasColumnName("description").HasColumnType("nvarchar(max)").IsRequired();
        builder.Property(video => video.Url).HasColumnName("url").HasMaxLength(2048).IsRequired();
        builder.Property(video => video.CreatedAt).HasColumnName("created_at").IsRequired();

        builder.HasMany(video => video.Categories)
            .WithOne()
            .HasForeignKey(category => category.VideoId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(video => video.Categories)
            .HasField("_categories")
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
