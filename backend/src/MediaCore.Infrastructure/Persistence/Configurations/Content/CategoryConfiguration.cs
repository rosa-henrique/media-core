using MediaCore.Domain.Categories;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MediaCore.Infrastructure.Persistence.Configurations.Content;

internal sealed class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.ToTable("categories");
        builder.HasKey(category => category.Id);
        builder.Property(category => category.Id).HasColumnName("id");
        builder.Property(category => category.Name).HasColumnName("name").HasMaxLength(100).IsRequired();
        builder.Property(category => category.Description).HasColumnName("description").HasColumnType("nvarchar(max)").IsRequired();
        builder.Property(category => category.CreatedAt).HasColumnName("created_at").IsRequired();
    }
}
