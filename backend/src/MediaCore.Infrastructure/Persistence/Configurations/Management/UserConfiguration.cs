using MediaCore.Domain.Users;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MediaCore.Infrastructure.Persistence.Configurations.Management;

internal sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("users");
        builder.HasKey(user => user.Id);
        builder.Property(user => user.Id).HasColumnName("id");
        builder.Property(user => user.Name).HasColumnName("name").HasMaxLength(200).IsRequired();
        builder.Property(user => user.Email).HasColumnName("email").HasMaxLength(320)
            .UseCollation("Latin1_General_100_CI_AS_SC").IsRequired();
        builder.HasIndex(user => user.Email).IsUnique();
        builder.Property(user => user.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.OwnsOne(user => user.Password, password =>
            password.Property<string>("_hash").HasColumnName("password_hash").HasMaxLength(512).IsRequired());
        builder.Navigation(user => user.Password).IsRequired();
    }
}
