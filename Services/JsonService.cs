using System.Text.Json;
using InventoryManagement.Models;

namespace InventoryManagement.Services;

/// <summary>
/// Handles serialization and deserialization of product lists to/from JSON files.
/// </summary>
public class JsonService
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    public List<Product> LoadFromFile(string filePath)
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException("JSON inventory file not found.", filePath);
        }

        string json = File.ReadAllText(filePath);
        if (string.IsNullOrWhiteSpace(json))
        {
            return new List<Product>();
        }

        return JsonSerializer.Deserialize<List<Product>>(json, SerializerOptions) ?? new List<Product>();
    }

    public void SaveToFile(string filePath, IEnumerable<Product> products)
    {
        string json = JsonSerializer.Serialize(products.ToList(), SerializerOptions);
        File.WriteAllText(filePath, json);
    }
}
