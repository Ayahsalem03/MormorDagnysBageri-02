using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Threading.Tasks;
using Client.DTOs;
using Client.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Client.ViewModels;

public partial class IngredientsViewModel : ViewModelBase
{
    private readonly IIngredientRepository _ingredientRepo;

    public SuppliersViewModel SupplierViewModel { get; }

    [ObservableProperty]
    public partial ObservableCollection<IngredientListDto> Ingredients
    { get; set; } = [];

    [ObservableProperty]
    public partial string ErrorMessage { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Name { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string ArticleNumber { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string PricePerKg { get; set; } = string.Empty;

    [ObservableProperty]
    public partial SupplierListDto? SelectedSupplier { get; set; }

    [ObservableProperty]
    public partial IngredientListDto? SelectedIngredient { get; set; }

    [ObservableProperty]
    public partial bool ShowEditForm { get; set; }

    [ObservableProperty]
    public partial string EditPrice { get; set; } = string.Empty;

    [ObservableProperty]
    public partial SupplierListDto? EditSupplier { get; set; }

    [ObservableProperty]
    public partial string EditIngredientName { get; set; } = string.Empty;

    public IngredientsViewModel(
        IIngredientRepository ingredientRepo,
        SuppliersViewModel supplierViewModel)
    {
        _ingredientRepo = ingredientRepo;
        SupplierViewModel = supplierViewModel;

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

    [RelayCommand]
    private async Task AddIngredientAsync()
    {
        try
        {
            ErrorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(Name))
            {
                ErrorMessage = "Ange råvarans namn.";
                return;
            }

            if (!TryParsePrice(PricePerKg, out decimal price))
            {
                ErrorMessage = "Ange ett giltigt pris.";
                return;
            }

            if (SelectedSupplier is null)
            {
                ErrorMessage = "Välj en leverantör.";
                return;
            }

            var ingredient = new CreateIngredientDto
            {
                Name = Name.Trim(),
                ArticleNumber = ArticleNumber.Trim(),
                PricePerKg = price,
                SupplierId = SelectedSupplier.SupplierId
            };

            var success = await _ingredientRepo.AddAsync(ingredient);

            if (!success)
            {
                ErrorMessage = "Kunde inte lägga till råvaran.";
                return;
            }

            ClearForm();
            await LoadIngredientsAsync();
        }
        catch (Exception)
        {
            ErrorMessage = "Ett fel uppstod när råvaran sparades.";
        }
    }

    [RelayCommand]
    private void EditIngredient(IngredientListDto ingredient)
    {
        ErrorMessage = string.Empty;

        SelectedIngredient = ingredient;
        EditIngredientName = ingredient.Name;
        EditPrice = ingredient.PricePerKg.ToString("F2");

        EditSupplier = null;

        foreach (var supplier in SupplierViewModel.Suppliers)
        {
            if (supplier.SupplierId == ingredient.SupplierId)
            {
                EditSupplier = supplier;
                break;
            }
        }

        ShowEditForm = true;
    }

    [RelayCommand]
    private async Task UpdateIngredientAsync()
    {
        if (SelectedIngredient is null)
            return;

        try
        {
            ErrorMessage = string.Empty;

            if (!TryParsePrice(EditPrice, out decimal price))
            {
                ErrorMessage = "Ange ett giltigt pris.";
                return;
            }

            if (EditSupplier is null &&
                SelectedIngredient.SupplierId.HasValue)
            {
                ErrorMessage = "Välj en leverantör.";
                return;
            }

            var ingredient = new UpdateIngredientDto
            {
                IngredientId = SelectedIngredient.IngredientId,
                PricePerKg = price,
                SupplierId = EditSupplier?.SupplierId
            };

            var success = await _ingredientRepo.UpdateAsync(ingredient);

            if (!success)
            {
                ErrorMessage = "Kunde inte uppdatera råvaran.";
                return;
            }

            CancelEdit();
            await LoadIngredientsAsync();
        }
        catch (Exception)
        {
            ErrorMessage = "Ett fel uppstod vid uppdatering.";
        }
    }

    [RelayCommand]
    private void CancelEdit()
    {
        ShowEditForm = false;
        SelectedIngredient = null;
        EditSupplier = null;
        EditPrice = string.Empty;
        EditIngredientName = string.Empty;
        ErrorMessage = string.Empty;
    }

    private static bool TryParsePrice(
        string value, out decimal price)
    {
        return decimal.TryParse(
            value.Trim().Replace(',', '.'),
            NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture,
            out price)
            && price >= 0
            && price == decimal.Round(price, 2);
    }

    private void ClearForm()
    {
        Name = string.Empty;
        ArticleNumber = string.Empty;
        PricePerKg = string.Empty;
        SelectedSupplier = null;
    }
}