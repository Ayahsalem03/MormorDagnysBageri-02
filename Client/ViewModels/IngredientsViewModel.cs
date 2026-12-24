using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Client.DTOs;
using Client.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Client.ViewModels;

public partial class IngredientsViewModel : ViewModelBase
{
    private readonly IIngredientRepository _ingredientRepo;

    [ObservableProperty]
    public partial ObservableCollection<IngredientListDto> Ingredients
    { get; set; } = [];

    [ObservableProperty]
    public partial string ErrorMessage { get; set; } = string.Empty;

    public IngredientsViewModel(IIngredientRepository ingredientRepo)
    {
        _ingredientRepo = ingredientRepo;
        _ = LoadIngredientsAsync();
    }

    [RelayCommand]
    private async Task LoadIngredientsAsync()
    {
        try
        {
            ErrorMessage = string.Empty;

            var ingredients = await _ingredientRepo.ListAllAsync();

            Ingredients = new ObservableCollection<IngredientListDto>(
                ingredients);
        }
        catch (Exception)
        {
            ErrorMessage = "Kunde inte hämta råvaror.";
        }
    }
}