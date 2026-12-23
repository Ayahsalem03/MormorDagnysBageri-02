using System.Collections.Generic;
using System.Threading.Tasks;
using Client.DTOs;

namespace Client.Interfaces;

public interface ISupplierRepository
{
    Task<List<SupplierListDto>> ListAllAsync();

    Task<bool> AddAsync(CreateSupplierDto supplier);

    Task<bool> DeleteAsync(int id);
}