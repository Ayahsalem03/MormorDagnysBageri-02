namespace Client.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    public SuppliersViewModel Suppliers { get; }
    public IngredientsViewModel Ingredients { get; }

    public MainViewModel(
        SuppliersViewModel suppliers,
        IngredientsViewModel ingredients)
    {
        Suppliers = suppliers;
        Ingredients = ingredients;
    }
}