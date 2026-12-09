
using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

public class CarTransactionConfiguration : IEntityTypeConfiguration<CarTransaction>
{
    public void Configure(EntityTypeBuilder<CarTransaction> builder)
    {
        builder.ToTable("cartransactions");

        builder.Property(p => p.Id)
            .HasColumnName("id");

        builder.Property(p => p.CarId)
            .HasColumnName("car_id")
            .IsRequired();

        builder.Property(p => p.CustomerId)
            .HasColumnName("customer_id")
            .IsRequired();

        builder.Property(p => p.TransactionType)
            .HasColumnName("transaction_type")
            .IsRequired();

        builder.Property(p => p.TransactionDate)
            .HasColumnName("transaction_date")
            .IsRequired();

        builder.Property(p => p.Price)
            .HasColumnName("price")
            .HasPrecision(12, 2)
            .IsRequired();

        builder
            .HasOne(t => t.Car)
            .WithMany(c => c.CarTransactions)
            .HasForeignKey(t => t.CarId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(t => t.Customer)
            .WithMany(c => c.CarTransactions)
            .HasForeignKey(t => t.CustomerId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);


    }
}
