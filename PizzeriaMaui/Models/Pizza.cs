using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;

namespace PizzeriaMaui.Models;

public class Pizza
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public decimal BasePrice { get; set; }
    public string ImageUrl { get; set; }
}

public class PizzaSize
{
    public string Size { get; set; }
    public decimal Multiplier { get; set; }
}

public partial class CartItem : ObservableObject
{
    public Pizza Pizza { get; set; }
    public PizzaSize Size { get; set; }
    public List<Ingredient> SelectedIngredients { get; set; }

    [ObservableProperty]
    private int quantity;

    public decimal TotalPrice { get; set; }

    public string IngredientsSummary => SelectedIngredients != null && SelectedIngredients.Any()
        ? "+ " + string.Join(", ", SelectedIngredients.Select(i => i.Name))
        : "Без доп. ингредиентов";
}

public class Order
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper();
    public List<CartItem> Items { get; set; }
    public decimal TotalAmount { get; set; }
    public DateTime OrderDate { get; set; } = DateTime.Now;
    public string CustomerName { get; set; }
    public string CustomerPhone { get; set; }
    public string DeliveryAddress { get; set; }
}