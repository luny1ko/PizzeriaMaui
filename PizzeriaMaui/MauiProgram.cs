using Microsoft.Extensions.Logging;
using PizzeriaMaui.Services;
using PizzeriaMaui.ViewModels;
using PizzeriaMaui.Views;

namespace PizzeriaMaui;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

#if DEBUG
        builder.Logging.AddDebug();
#endif

        // 1. Регистрация Сервисов
        builder.Services.AddSingleton<CartService>();
        builder.Services.AddSingleton<PizzaService>();
        builder.Services.AddSingleton<OrderService>();

        // 2. Регистрация ViewModels
        builder.Services.AddTransient<MenuViewModel>();
        builder.Services.AddTransient<ConstructorViewModel>();
        builder.Services.AddTransient<CartViewModel>();
        // Если CheckoutViewModel еще не создана, закомментируйте строку ниже
        // builder.Services.AddTransient<CheckoutViewModel>();

        // 3. Регистрация Страниц (Views)
        builder.Services.AddTransient<MenuPage>();
        builder.Services.AddTransient<ConstructorPage>();
        builder.Services.AddTransient<CartPage>();
        builder.Services.AddTransient<OrdersHistoryPage>();
        // Если CheckoutPage еще не создана, закомментируйте строку ниже
        // builder.Services.AddTransient<CheckoutPage>();

        return builder.Build();
    }
}