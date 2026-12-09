using System;
using System.Reflection;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace Client.Factories;

public class DatabaseDesignTimeFactory : IDesignTimeDbContextFactory<CarsDbContext>
{
    public CarsDbContext CreateDbContext(string[] args)
    {
        var host = Host.CreateApplicationBuilder();
        host.Configuration.AddUserSecrets(Assembly.GetExecutingAssembly());

        var connectionString = host.Configuration.GetConnectionString("pgsql");

        var builder = new DbContextOptionsBuilder<CarsDbContext>();
        builder.UseNpgsql(connectionString);

        return new CarsDbContext(builder.Options);
    }
}