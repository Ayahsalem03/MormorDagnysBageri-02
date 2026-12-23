using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Client.Data;
using Client.DTOs;
using Client.Entities;
using Client.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Client.Repositories;

public class IngredientRepository(
    IDbContextFactory<BakeryDbContext> factory)
    : IIngredientRepository
{
    public async Task<List<IngredientListDto>> ListAllAsync()
    {
        await using var context = await factory.CreateDbContextAsync();

        return await context.Ingredients
            .OrderBy(i => i.Name)
            .Select(i => new IngredientListDto
            {
                IngredientId = i.IngredientId,
                Name = i.Name,
                ArticleNumber = i.ArticleNumber,
                PricePerKg = i.PricePerKg,
                SupplierId = i.SupplierId,
                SupplierName = i.Supplier != null
                    ? i.Supplier.Name
                    : "Saknas"
            })
            .ToListAsync();
    }

    public async Task<bool> AddAsync(CreateIngredientDto ingredient)
    {
        await using var context = await factory.CreateDbContextAsync();

        if (string.IsNullOrWhiteSpace(ingredient.Name)
            || ingredient.PricePerKg < 0)
            return false;

        var supplierExists = await context.Suppliers
            .AnyAsync(s => s.SupplierId == ingredient.SupplierId);

        if (!supplierExists)
            return false;

        var newIngredient = new Ingredient
        {
            Name = ingredient.Name.Trim(),
            ArticleNumber = ingredient.ArticleNumber,
            PricePerKg = ingredient.PricePerKg,
            SupplierId = ingredient.SupplierId
        };

        context.Ingredients.Add(newIngredient);

        return await context.SaveChangesAsync() > 0;
    }

    public async Task<bool> UpdateAsync(UpdateIngredientDto ingredient)
    {
        await using var context = await factory.CreateDbContextAsync();

        var existingIngredient = await context.Ingredients
            .FindAsync(ingredient.IngredientId);

        if (existingIngredient is null || ingredient.PricePerKg < 0)
            return false;

        if (ingredient.SupplierId.HasValue)
        {
            var supplierExists = await context.Suppliers
                .AnyAsync(s => s.SupplierId == ingredient.SupplierId);

            if (!supplierExists)
                return false;
        }

        existingIngredient.PricePerKg = ingredient.PricePerKg;
        existingIngredient.SupplierId = ingredient.SupplierId;

        await context.SaveChangesAsync();

        return true;
    }
}