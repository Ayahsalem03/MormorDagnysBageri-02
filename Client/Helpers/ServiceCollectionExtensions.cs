using Client.Data;
using Client.Interfaces;
using Client.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Client.Helpers;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection collection,
        string connectionString)
    {
        collection.AddDbContextFactory<BakeryDbContext>(options =>
        {
            options.UseNpgsql(connectionString);
        });

        collection.AddTransient<ISupplierRepository, SupplierRepository>();

        collection.AddTransient<IIngredientRepository, IngredientRepository>();

        return collection;
    }
}