using System;
using System.Reflection;
using Client.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace Client.Factories;

public class DatabaseDesignTimeFactory
    : IDesignTimeDbContextFactory<BakeryDbContext>
{
    public BakeryDbContext CreateDbContext(string[] args)
    {
        var host = Host.CreateApplicationBuilder();

        host.Configuration.AddUserSecrets(
            Assembly.GetExecutingAssembly());

        var connectionString =
            host.Configuration.GetConnectionString("pgsql")
            ?? throw new InvalidOperationException(
                "Connection string saknas.");

        var builder =
            new DbContextOptionsBuilder<BakeryDbContext>();

        builder.UseNpgsql(connectionString);

        return new BakeryDbContext(builder.Options);
    }
}