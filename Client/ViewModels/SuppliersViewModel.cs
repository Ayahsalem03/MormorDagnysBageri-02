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
}