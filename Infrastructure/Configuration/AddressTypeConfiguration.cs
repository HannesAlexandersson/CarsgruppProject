using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

public class AddressTypeConfiguration : IEntityTypeConfiguration<AddressType>
{
    public void Configure(EntityTypeBuilder<AddressType> builder)
    {
        builder.ToTable("addresstypes");

        builder.Property(p => p.Id)
            .HasColumnName("id");

        builder.Property(p => p.AddressTypeName)
            .HasColumnName("addresstypename")
            .HasMaxLength(50)
            .IsUnicode(false)
            .IsRequired();

        builder.HasIndex(p => p.AddressTypeName)
            .IsUnique();
    }
}
