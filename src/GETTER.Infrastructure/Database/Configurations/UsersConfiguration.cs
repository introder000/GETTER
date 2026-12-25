using GETTER.Domain.Common.ValueObjects;
using GETTER.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GETTER.Infrastructure.Database.Configurations;

internal sealed class UsersConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");

        builder.Property<int>("InternalId").HasColumnName("Id").ValueGeneratedOnAdd();
        builder.HasKey("InternalId").IsClustered();

        builder.Property(w => w.Id).HasColumnName("PublicId").ValueGeneratedNever();
        builder.HasIndex(w => w.Id).IsUnique();

        builder.Property(w => w.FirstName).IsRequired().HasMaxLength(50);
        builder.Property(w => w.LastName).IsRequired().HasMaxLength(50);

        builder.Property(w => w.Email)
        .HasConversion(e => e.Value, text => Email.Create(text))
        .IsRequired().HasMaxLength(255);

        builder.Property(w => w.Phone)
        .HasConversion(p => p.Value, text => Phone.Create(text))
        .IsRequired().HasMaxLength(16);

        builder.HasIndex(w => w.Email).IsUnique();
    }
}
