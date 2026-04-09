using CommunityToolkit.Mvvm.ComponentModel;

namespace PizzeriaMaui.Models;

public partial class Ingredient : ObservableObject
{
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }

    [ObservableProperty]
    private bool _isSelected; // Генератор сам создаст публичное свойство IsSelected
}