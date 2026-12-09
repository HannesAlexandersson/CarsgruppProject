using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

public class PostalCodeConfiguration : IEntityTypeConfiguration<PostalCode>
{
    public void Configure(EntityTypeBuilder<PostalCode> builder)
    {
        builder.ToTable("postalcodes");

        builder.Property(p => p.Id)
            .HasColumnName("id");

        builder.Property(p => p.Code)
            .HasColumnName("code")
            .HasMaxLength(10)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(p => p.CityId)
            .HasColumnName("city_id")
            .IsRequired();

        builder
            .HasOne(p => p.Cities)
            .WithMany(c => c.PostalCodes)
            .HasForeignKey(p => p.CityId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(p => new { p.Code, p.CityId })
            .IsUnique();
    }
}
