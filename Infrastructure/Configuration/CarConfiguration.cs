using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

public class CarConfiguration : IEntityTypeConfiguration<Car>
{
    public void Configure(EntityTypeBuilder<Car> builder)
    {
        builder.ToTable("cars");

        builder.Property(p => p.Id)
            .HasColumnName("id");

        builder.Property(p => p.Make)
            .HasColumnName("make")
            .HasMaxLength(80)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(p => p.Model)
            .HasColumnName("model")
            .HasMaxLength(80)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(p => p.ModelYear)
            .HasColumnName("modelyear")
            .IsRequired();

        builder.Property(p => p.RegistrationNumber)
            .HasColumnName("registrationnumber")
            .HasMaxLength(20)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(p => p.Color)
            .HasColumnName("color")
            .HasMaxLength(40)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(p => p.Doors)
            .HasColumnName("doors");

        builder.Property(p => p.PurchasePrice)
            .HasColumnName("purchaseprice")
            .HasPrecision(12, 2);

        builder.Property(p => p.SellingPrice)
            .HasColumnName("sellingprice")
            .HasPrecision(12, 2);

        builder.Property(p => p.HasWinterTires)
            .HasColumnName("haswintertires");

        builder.Property(p => p.HasSummerTires)
            .HasColumnName("hassummertires");

        builder.Property(p => p.NumberOfKeys)
            .HasColumnName("numberofkeys");

        builder.Property(p => p.HasAllKeys)
            .HasColumnName("hasallkeys");

        builder.Property(p => p.ManufacturerId)
            .HasColumnName("manufacturer_id");

        builder.HasIndex(p => p.RegistrationNumber)
            .IsUnique();

        builder
            .HasOne(c => c.Manufacturer)
            .WithMany(m => m.Cars)
            .HasForeignKey(c => c.ManufacturerId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
    }
}