using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PizzeriaMaui.Models;
using PizzeriaMaui.Services;
using System.Collections.ObjectModel;

namespace PizzeriaMaui.ViewModels
{
    [QueryProperty(nameof(PizzaId), "pizzaId")]
    public partial class ConstructorViewModel : ObservableObject
    {
        private readonly PizzaService _pizzaService;
        private readonly CartService _cartService;

        // Поля с [ObservableProperty] автоматически создают публичные свойства с Большой буквы
        [ObservableProperty]
        private int _pizzaId;

        [ObservableProperty]
        private Pizza _selectedPizza;

        [ObservableProperty]
        private PizzaSize _selectedSize;

        [ObservableProperty]
        private int _quantity;

        [ObservableProperty]
        private decimal _currentPrice;

        public ObservableCollection<PizzaSize> Sizes { get; } = new();
        public ObservableCollection<Ingredient> Ingredients { get; } = new();

        public ConstructorViewModel(PizzaService pizzaService, CartService cartService)
        {
            _pizzaService = pizzaService;
            _cartService = cartService;

            foreach (var s in _pizzaService.GetSizes()) Sizes.Add(s);
            foreach (var i in _pizzaService.GetIngredients())
            {
                i.PropertyChanged += (s, e) => CalculatePrice();
                Ingredients.Add(i);
            }

            SelectedSize = Sizes.FirstOrDefault();
            Quantity = 1;
        }

        partial void OnPizzaIdChanged(int value)
        {
            SelectedPizza = _pizzaService.GetPizzas().FirstOrDefault(p => p.Id == value);
            CalculatePrice();
        }

        partial void OnSelectedSizeChanged(PizzaSize value) => CalculatePrice();
        partial void OnQuantityChanged(int value) => CalculatePrice();

        [RelayCommand]
        private void ToggleIngredient(Ingredient ingredient)
        {
            if (ingredient == null) return;

            // Переключаем галочку
            ingredient.IsSelected = !ingredient.IsSelected;

            // Принудительно пересчитываем цену
            CalculatePrice();
        }

        private void CalculatePrice()
        {
            if (SelectedPizza == null || SelectedSize == null) return;

            decimal basePrice = SelectedPizza.BasePrice * SelectedSize.Multiplier;
            decimal ingPrice = Ingredients.Where(i => i.IsSelected).Sum(i => i.Price);

            CurrentPrice = (basePrice + ingPrice) * Quantity;
        }

        [RelayCommand]
        private async Task AddToCart()
        {
            var item = new CartItem
            {
                Pizza = SelectedPizza,
                Size = SelectedSize,
                Quantity = Quantity,
                TotalPrice = CurrentPrice,
                SelectedIngredients = Ingredients.Where(i => i.IsSelected).ToList()
            };
            _cartService.AddToCart(item);
            await Shell.Current.GoToAsync("..");
        }
    }
}