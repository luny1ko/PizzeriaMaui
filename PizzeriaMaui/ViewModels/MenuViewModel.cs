using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PizzeriaMaui.Models;
using PizzeriaMaui.Services;
using PizzeriaMaui.Views;
using System.Collections.ObjectModel;

namespace PizzeriaMaui.ViewModels;

public partial class MenuViewModel : ObservableObject
{
    private readonly PizzaService _pizzaService;
    public ObservableCollection<Pizza> Pizzas { get; } = new();

    public MenuViewModel(PizzaService pizzaService)
    {
        _pizzaService = pizzaService;
        // Загружаем список пицц из сервиса
        foreach (var p in _pizzaService.GetPizzas()) Pizzas.Add(p);
    }

    [RelayCommand]
    private async Task SelectPizza(Pizza pizza)
    {
        if (pizza == null) return;
        // Переход в конструктор с передачей ID выбранной пиццы
        await Shell.Current.GoToAsync($"{nameof(ConstructorPage)}?pizzaId={pizza.Id}");
    }
}