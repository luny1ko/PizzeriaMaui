using PizzeriaMaui.ViewModels;

namespace PizzeriaMaui.Views;

public partial class CartPage : ContentPage
{
    // Мы должны передать сюда ViewModel, чтобы данные отобразились
    public CartPage(CartViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}