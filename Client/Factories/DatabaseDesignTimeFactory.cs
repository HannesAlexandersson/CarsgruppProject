using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;


namespace Client.Factories;

public class DatabaseDesignTimeFactory : IDesignTimeDbContextFactory<CarsDbContext>
{
    public CarsDbContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .AddUserSecrets<CarsDbContext>()
            .Build();

        var connectionString =
            configuration.GetConnectionString("pgsql");

        var options = new DbContextOptionsBuilder<CarsDbContext>();

        options.UseNpgsql(connectionString);

        return new CarsDbContext(options.Options);
    }
}
