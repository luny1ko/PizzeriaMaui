using PizzeriaMaui.Services;

namespace PizzeriaMaui.Views; // ПРОВЕРЬ ЭТУ СТРОКУ

public partial class OrdersHistoryPage : ContentPage
{
    private readonly OrderService _orderService;

    public OrdersHistoryPage(OrderService orderService)
    {
        InitializeComponent();
        _orderService = orderService;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        // После этого OrdersList должен перестать гореть красным
        var orders = await _orderService.GetOrdersAsync();
        OrdersList.ItemsSource = orders;
    }
}