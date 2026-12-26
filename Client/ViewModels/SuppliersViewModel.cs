using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Client.DTOs;
using Client.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Client.ViewModels;

public partial class SuppliersViewModel : ViewModelBase
{
    private readonly ISupplierRepository _supplierRepo;

    [ObservableProperty]
    public partial ObservableCollection<SupplierListDto> Suppliers
    { get; set; } = [];

    [ObservableProperty]
    public partial string ErrorMessage { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Name { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string ContactPerson { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Phone { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Email { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Street { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string PostalCode { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string City { get; set; } = string.Empty;

    [ObservableProperty]
    public partial SupplierListDto? SelectedSupplier { get; set; }

    [ObservableProperty]
    public partial bool ShowConfirmation { get; set; }

    [ObservableProperty]
    public partial string ConfirmationMessage { get; set; }
        = string.Empty;

    public SuppliersViewModel(ISupplierRepository supplierRepo)
    {
        _supplierRepo = supplierRepo;
        _ = LoadSuppliersAsync();
    }

    [RelayCommand]
    private async Task LoadSuppliersAsync()
    {
        try
        {
            ErrorMessage = string.Empty;

            var suppliers = await _supplierRepo.ListAllAsync();

            Suppliers = new ObservableCollection<SupplierListDto>(
                suppliers);
        }
        catch (Exception)
        {
            ErrorMessage = "Kunde inte hämta leverantörer.";
        }
    }

    [RelayCommand]
    private async Task AddSupplierAsync()
    {
        try
        {
            ErrorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(Name))
            {
                ErrorMessage = "Ange leverantörens namn.";
                return;
            }

            if ((!string.IsNullOrWhiteSpace(Street) ||
                 !string.IsNullOrWhiteSpace(PostalCode)) &&
                 string.IsNullOrWhiteSpace(City))
            {
                ErrorMessage = "Ange stad för adressen.";
                return;
            }

            var supplier = new CreateSupplierDto
            {
                Name = Name.Trim(),
                ContactPerson = ContactPerson,
                Phone = Phone,
                Email = Email,
                Street = Street,
                PostalCode = PostalCode,
                City = City
            };

            var success = await _supplierRepo.AddAsync(supplier);

            if (!success)
            {
                ErrorMessage = "Kunde inte lägga till leverantören.";
                return;
            }

            ClearForm();
            await LoadSuppliersAsync();
        }
        catch (Exception)
        {
            ErrorMessage = "Ett fel uppstod när leverantören sparades.";
        }
    }

    [RelayCommand]
    private void DeleteSupplier(SupplierListDto supplier)
    {
        SelectedSupplier = supplier;

        ConfirmationMessage =
            $"Vill du ta bort {supplier.Name}?";

        ShowConfirmation = true;
    }

    [RelayCommand]
    private async Task ConfirmDeleteAsync()
    {
        if (SelectedSupplier is null)
            return;

        try
        {
            ErrorMessage = string.Empty;

            var success = await _supplierRepo.DeleteAsync(
                SelectedSupplier.SupplierId);

            if (!success)
            {
                ErrorMessage = "Kunde inte ta bort leverantören.";
                return;
            }

            ShowConfirmation = false;
            SelectedSupplier = null;

            await LoadSuppliersAsync();
        }
        catch (Exception)
        {
            ErrorMessage = "Ett fel uppstod vid borttagning.";
        }
    }

    [RelayCommand]
    private void CancelDelete()
    {
        ShowConfirmation = false;
        SelectedSupplier = null;
        ConfirmationMessage = string.Empty;
    }

    private void ClearForm()
    {
        Name = string.Empty;
        ContactPerson = string.Empty;
        Phone = string.Empty;
        Email = string.Empty;
        Street = string.Empty;
        PostalCode = string.Empty;
        City = string.Empty;
    }
}