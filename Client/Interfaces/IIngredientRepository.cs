using System.Collections.Generic;
using System.Threading.Tasks;
using Client.DTOs;

namespace Client.Interfaces;

public interface IIngredientRepository
{
    Task<List<IngredientListDto>> ListAllAsync();

    Task<bool> AddAsync(CreateIngredientDto ingredient);

    Task<bool> UpdateAsync(UpdateIngredientDto ingredient);
}