using System.Text.Json;
using PizzeriaMaui.Models;
using System.Diagnostics;

namespace PizzeriaMaui.Services;

public class OrderService
{
    // Этот путь найдет твою папку с проектом (поднимаемся на 5 уровней вверх из bin/Debug/...)
    private readonly string _filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..\\..\\..\\..\\..\\orders.json");

    public OrderService()
    {
        // При запуске в окне "Вывод" будет точный путь
        Debug.WriteLine($"------------------------------------------");
        Debug.WriteLine($"ФАЙЛ БУДЕТ ТУТ: {Path.GetFullPath(_filePath)}");
        Debug.WriteLine($"------------------------------------------");
    }

    public async Task SaveOrderAsync(Order order)
    {
        try
        {
            var orders = await GetOrdersAsync();
            orders.Insert(0, order);

            var options = new JsonSerializerOptions { WriteIndented = true };
            var json = JsonSerializer.Serialize(orders, options);

            // Сохраняем
            await File.WriteAllTextAsync(_filePath, json);

            // А ТЕПЕРЬ ФИШКА: Автоматически открыть эту папку в проводнике после заказа
            // Чтобы ты сразу увидел файл
            Process.Start("explorer.exe", $"/select,\"{Path.GetFullPath(_filePath)}\"");
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Ошибка сохранения: {ex.Message}");
        }
    }

    public async Task<List<Order>> GetOrdersAsync()
    {
        try
        {
            if (!File.Exists(_filePath)) return new List<Order>();

            var json = await File.ReadAllTextAsync(_filePath);
            if (string.IsNullOrWhiteSpace(json)) return new List<Order>();

            return JsonSerializer.Deserialize<List<Order>>(json) ?? new List<Order>();
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Ошибка чтения: {ex.Message}");
            return new List<Order>();
        }
    }
}