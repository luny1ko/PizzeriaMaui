using PizzeriaMaui.ViewModels;

namespace PizzeriaMaui.Views;

public partial class MenuPage : ContentPage
{
    public MenuPage(MenuViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}