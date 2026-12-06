namespace InventoryManagement.Models;

/// <summary>
/// Represents a product in the inventory, shared across File Mode (JSON) and Database Mode (ODBC).
/// </summary>
public class Product
{
    public int ProductID { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public string Description { get; set; } = string.Empty;

    public Product Clone() => new()
    {
        ProductID = ProductID,
        Name = Name,
        Category = Category,
        Price = Price,
        Quantity = Quantity,
        Description = Description
    };
}
