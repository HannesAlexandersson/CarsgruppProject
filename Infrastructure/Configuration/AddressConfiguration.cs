
using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

public class AddressConfiguration : IEntityTypeConfiguration<Address>
{
    public void Configure(EntityTypeBuilder<Address> builder)
    {
        builder.ToTable("addresses");

        builder.Property(p => p.Id)
            .HasColumnName("id");

        builder.Property(p => p.AddressLine)
            .HasColumnName("addressline")
            .HasMaxLength(150)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(p => p.PostalCodeId)
            .HasColumnName("postalcode_id")
            .IsRequired();

        builder.Property(p => p.AddressTypeId)
            .HasColumnName("addresstype_id")
            .IsRequired();

        builder
            .HasOne(a => a.PostalCode)
            .WithMany(p => p.Addresses)
            .HasForeignKey(a => a.PostalCodeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(a => a.AddressType)
            .WithMany(t => t.Addresses)
            .HasForeignKey(a => a.AddressTypeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
