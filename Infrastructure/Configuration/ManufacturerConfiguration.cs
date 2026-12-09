using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Infrastructure.Configuration;

public class ManufactorerConfiguration : IEntityTypeConfiguration<Manufacturer>
{
    public void Configure(EntityTypeBuilder<Manufacturer> builder)
    {
        builder.ToTable("manufacturers");

        builder.Property(p => p.Name)
            .HasColumnName("manufacturername")
            .HasMaxLength(80)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(p => p.Id)
            .HasColumnName("id");

        builder.HasIndex(n => n.Name).IsUnique();

        builder
            .HasMany(a => a.Addresses)
            .WithMany(m => m.Manufacturers)
            .UsingEntity("manufactureraddresses",
                r => r.HasOne(typeof(Address)).WithMany()
                    .HasForeignKey("address_id")
                    .OnDelete(DeleteBehavior.Restrict),
                l => l.HasOne(typeof(Manufacturer)).WithMany()
                    .HasForeignKey("manufacturer_id")
                    .OnDelete(DeleteBehavior.Restrict)
            );

        builder
            .HasMany(m => m.Cars)
            .WithOne(c => c.Manufacturer)
            .HasForeignKey(c => c.ManufacturerId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
    }
}
