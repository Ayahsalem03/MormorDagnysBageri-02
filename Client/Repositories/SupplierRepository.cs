using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Client.Data;
using Client.DTOs;
using Client.Entities;
using Client.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Client.Repositories;

public class SupplierRepository(
    IDbContextFactory<BakeryDbContext> factory)
    : ISupplierRepository
{
    public async Task<List<SupplierListDto>> ListAllAsync()
    {
        await using var context = await factory.CreateDbContextAsync();

        return await context.Suppliers
            .OrderBy(s => s.Name)
            .Select(s => new SupplierListDto
            {
                SupplierId = s.SupplierId,
                Name = s.Name,
                ContactPerson = s.ContactPerson,
                Phone = s.Phone,
                Email = s.Email,
                Street = s.Address != null ? s.Address.Street : null,
                PostalCode = s.Address != null ? s.Address.PostalCode : null,
                City = s.Address != null ? s.Address.City : null
            })
            .ToListAsync();
    }

    public async Task<bool> AddAsync(CreateSupplierDto supplier)
    {
        await using var context = await factory.CreateDbContextAsync();

        if (string.IsNullOrWhiteSpace(supplier.Name))
            return false;

        var newSupplier = new Supplier
        {
            Name = supplier.Name.Trim(),
            ContactPerson = supplier.ContactPerson,
            Phone = supplier.Phone,
            Email = supplier.Email
        };

        if (!string.IsNullOrWhiteSpace(supplier.City))
        {
            newSupplier.Address = new Address
            {
                Street = supplier.Street,
                PostalCode = supplier.PostalCode,
                City = supplier.City.Trim()
            };
        }
        else if (!string.IsNullOrWhiteSpace(supplier.Street)
            || !string.IsNullOrWhiteSpace(supplier.PostalCode))
        {
            return false;
        }

        context.Suppliers.Add(newSupplier);

        return await context.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        await using var context = await factory.CreateDbContextAsync();

        var supplier = await context.Suppliers.FindAsync(id);

        if (supplier is null)
            return false;

        context.Suppliers.Remove(supplier);

        return await context.SaveChangesAsync() > 0;
    }
}