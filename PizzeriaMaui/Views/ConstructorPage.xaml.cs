using PizzeriaMaui.ViewModels;

namespace PizzeriaMaui.Views;

public partial class ConstructorPage : ContentPage
{
    public ConstructorPage(ConstructorViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}