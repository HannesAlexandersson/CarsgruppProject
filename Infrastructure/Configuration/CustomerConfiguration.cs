
using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("customers");

        builder.Property(p => p.Id)
            .HasColumnName("id");

        builder.Property(p => p.FirstName)
            .HasColumnName("firstname")
            .HasMaxLength(80)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(p => p.LastName)
            .HasColumnName("lastname")
            .HasMaxLength(80)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(p => p.Email)
            .HasColumnName("email")
            .HasMaxLength(254)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(p => p.Phone)
            .HasColumnName("phone")
            .HasMaxLength(20)
            .IsUnicode(false);

        builder
            .HasMany(c => c.Addresses)
            .WithMany(a => a.Customers)
            .UsingEntity("customeraddresses",
                r => r.HasOne(typeof(Address)).WithMany()
                    .HasForeignKey("address_id")
                    .OnDelete(DeleteBehavior.Restrict),
                l => l.HasOne(typeof(Customer)).WithMany()
                    .HasForeignKey("customer_id")
                    .OnDelete(DeleteBehavior.Restrict)
            );
    }
}
