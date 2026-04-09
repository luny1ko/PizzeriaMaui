using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PizzeriaMaui.Models;
using PizzeriaMaui.Services;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace PizzeriaMaui.ViewModels;

public partial class CartViewModel : ObservableObject
{
    private readonly CartService _cartService;
    private readonly OrderService _orderService; // Добавляем новый сервис

    public ObservableCollection<CartItem> CartItems => _cartService.Items;

    [ObservableProperty]
    private decimal _totalAmount;

    // Обновляем конструктор — теперь он принимает два сервиса
    public CartViewModel(CartService cartService, OrderService orderService)
    {
        _cartService = cartService;
        _orderService = orderService;

        UpdateTotal();
        // Следим за изменениями в корзине (добавление/удаление)
        CartItems.CollectionChanged += (s, e) => UpdateTotal();
    }

    private void UpdateTotal() => TotalAmount = _cartService.GetTotalAmount();

    [RelayCommand]
    private void RemoveItem(CartItem item) => _cartService.RemoveFromCart(item);

    [RelayCommand]
    private async Task Checkout()
    {
        // 1. Проверяем, не пуста ли корзина
        if (CartItems.Count == 0)
        {
            await Shell.Current.DisplayAlert("Корзина пуста", "Добавьте хотя бы одну пиццу", "ОК");
            return;
        }

        // 2. Создаем объект заказа для сохранения в историю
        var newOrder = new Order
        {
            Items = CartItems.ToList(), // Копируем текущие товары из корзины
            TotalAmount = TotalAmount,
            OrderDate = DateTime.Now,
            // Здесь можно добавить ввод данных, но пока оставим заглушку
            CustomerName = "Покупатель",
            DeliveryAddress = "Самовывоз"
        };

        try
        {
            // 3. Сохраняем в JSON через OrderService
            await _orderService.SaveOrderAsync(newOrder);

            // 4. Показываем красивое уведомление
            await Shell.Current.DisplayAlert("Заказ принят!",
                $"Ваш заказ №{newOrder.Id} успешно оформлен и сохранен в историю.", "ОК");

            // 5. Очищаем корзину
            _cartService.ClearCart();
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Ошибка", "Не удалось сохранить заказ: " + ex.Message, "ОК");
        }
    }
}