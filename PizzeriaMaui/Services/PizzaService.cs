using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PizzeriaMaui.Models;

namespace PizzeriaMaui.Services
{
    public class PizzaService
    {
        public List<Pizza> GetPizzas() => new()
{
            new Pizza { Id = 1, Name = "Маргарита", BasePrice = 350, Description = "Классика: томаты, моцарелла и свежий базилик", ImageUrl = "margherita.png" },
            new Pizza { Id = 2, Name = "Пепперони", BasePrice = 450, Description = "Пикантные колбаски пепперони и много сыра", ImageUrl = "pepperoni.png" },
    
            // Новые пиццы:
            new Pizza { Id = 3, Name = "Четыре сыра", BasePrice = 600, Description = "Пармезан, моцарелла, чеддер и благородный дорблю", ImageUrl = "four_cheese.png" },
            new Pizza { Id = 4, Name = "Цыпленок Барбекю", BasePrice = 550, Description = "Куриное филе, соус барбекю, красный лук и бекон", ImageUrl = "bbq_chicken.png" },
            new Pizza { Id = 5, Name = "Гавайская", BasePrice = 480, Description = "Необычное сочетание нежной ветчины и сладкого ананаса", ImageUrl = "hawaiian.png" },
            new Pizza { Id = 6, Name = "Диабло", BasePrice = 520, Description = "Очень острая: халапеньо, острые колбаски и соус чили", ImageUrl = "diablo.png" },
            new Pizza { Id = 7, Name = "Грибная", BasePrice = 420, Description = "Ароматные шампиньоны, вешенки и сливочный соус", ImageUrl = "mushroom.png" }
        };

        public List<Ingredient> GetIngredients() => new()
        {
            new Ingredient { Id = 1, Name = "Сыр", Price = 50 },
            new Ingredient { Id = 2, Name = "Бекон", Price = 80 },
            new Ingredient { Id = 3, Name = "Грибы", Price = 40 },
            new Ingredient { Id = 4, Name = "Оливки", Price = 30 }
        };

        public List<PizzaSize> GetSizes() => new()
        {
            new PizzaSize { Size = "Маленькая", Multiplier = 1.0m },
            new PizzaSize { Size = "Средняя", Multiplier = 1.3m },
            new PizzaSize { Size = "Большая", Multiplier = 1.6m }
        };
    }
}