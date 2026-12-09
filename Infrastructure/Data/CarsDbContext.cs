
using Core.Entities;
using Infrastructure.Configuration;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data
{
    public class CarsDbContext(DbContextOptions options) : DbContext(options)
    {
        // uncomment when enities are available
        public DbSet<Manufacturer> Manufacturers { get; set; }
        public DbSet<Car> Cars { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Address> Addresses { get; set; }
        public DbSet<AddressType> AddressTypes { get; set; }
        public DbSet<PostalCode> PostalCodes { get; set; }
        public DbSet<City> Cities { get; set; }
        public DbSet<CarTransaction> Transactions { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // uncomment when enities are available
            modelBuilder.ApplyConfiguration(new ManufactorerConfiguration());
            modelBuilder.ApplyConfiguration(new CarConfiguration());
            modelBuilder.ApplyConfiguration(new CustomerConfiguration());
            modelBuilder.ApplyConfiguration(new CarTransactionConfiguration());
            /*  
            
            
             modelBuilder.ApplyConfiguration(new AddressConfiguration());
            
             modelBuilder.ApplyConfiguration(new PostalCodeConfiguration());
             modelBuilder.ApplyConfiguration(new CityConfiguration());
             modelBuilder.ApplyConfiguration(new AddressTypeConfiguration()); */
        }
    }
}