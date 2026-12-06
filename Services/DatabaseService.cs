using System.Data;
using System.Data.Odbc;
using InventoryManagement.Models;

namespace InventoryManagement.Services;

/// <summary>
/// Handles CRUD operations against any ODBC-compatible database.
/// </summary>
public class DatabaseService : IDisposable
{
    private OdbcConnection? _connection;

    public bool IsConnected => _connection is { State: ConnectionState.Open };

    public string ConnectionString { get; private set; } = string.Empty;

    public void Connect(string connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new ArgumentException("Connection string cannot be empty.", nameof(connectionString));
        }

        Disconnect();

        var conn = new OdbcConnection(connectionString);
        conn.Open();
        _connection = conn;
        ConnectionString = connectionString;
    }

    public void Disconnect()
    {
        if (_connection != null)
        {
            if (_connection.State != ConnectionState.Closed)
            {
                _connection.Close();
            }
            _connection.Dispose();
            _connection = null;
        }
        ConnectionString = string.Empty;
    }

    public List<Product> GetAllProducts()
    {
        EnsureConnected();

        const string sql = "SELECT ProductID, Name, Category, Price, Quantity, Description FROM Products ORDER BY ProductID";
        using var cmd = new OdbcCommand(sql, _connection);
        using var reader = cmd.ExecuteReader();

        var products = new List<Product>();
        while (reader.Read())
        {
            products.Add(new Product
            {
                ProductID = reader.GetInt32(0),
                Name = reader.IsDBNull(1) ? string.Empty : reader.GetString(1),
                Category = reader.IsDBNull(2) ? string.Empty : reader.GetString(2),
                Price = reader.IsDBNull(3) ? 0m : Convert.ToDecimal(reader.GetValue(3)),
                Quantity = reader.IsDBNull(4) ? 0 : Convert.ToInt32(reader.GetValue(4)),
                Description = reader.IsDBNull(5) ? string.Empty : reader.GetString(5)
            });
        }

        return products;
    }

    public void InsertProduct(Product product)
    {
        EnsureConnected();

        const string sql = "INSERT INTO Products (ProductID, Name, Category, Price, Quantity, Description) VALUES (?, ?, ?, ?, ?, ?)";
        using var cmd = new OdbcCommand(sql, _connection);
        AddProductParameters(cmd, product, includeIdFirst: true);
        cmd.ExecuteNonQuery();
    }

    public void UpdateProduct(Product product)
    {
        EnsureConnected();

        const string sql = "UPDATE Products SET Name = ?, Category = ?, Price = ?, Quantity = ?, Description = ? WHERE ProductID = ?";
        using var cmd = new OdbcCommand(sql, _connection);
        cmd.Parameters.AddWithValue("@Name", product.Name);
        cmd.Parameters.AddWithValue("@Category", product.Category);
        cmd.Parameters.AddWithValue("@Price", product.Price);
        cmd.Parameters.AddWithValue("@Quantity", product.Quantity);
        cmd.Parameters.AddWithValue("@Description", product.Description);
        cmd.Parameters.AddWithValue("@ProductID", product.ProductID);
        cmd.ExecuteNonQuery();
    }

    public void DeleteProduct(int productId)
    {
        EnsureConnected();

        const string sql = "DELETE FROM Products WHERE ProductID = ?";
        using var cmd = new OdbcCommand(sql, _connection);
        cmd.Parameters.AddWithValue("@ProductID", productId);
        cmd.ExecuteNonQuery();
    }

    public int ImportProducts(IEnumerable<Product> products)
    {
        EnsureConnected();

        var existingIds = GetAllProducts().Select(p => p.ProductID).ToHashSet();
        int imported = 0;

        foreach (var product in products)
        {
            if (existingIds.Contains(product.ProductID))
            {
                UpdateProduct(product);
            }
            else
            {
                InsertProduct(product);
                existingIds.Add(product.ProductID);
            }
            imported++;
        }

        return imported;
    }

    private static void AddProductParameters(OdbcCommand cmd, Product product, bool includeIdFirst)
    {
        if (includeIdFirst)
        {
            cmd.Parameters.AddWithValue("@ProductID", product.ProductID);
        }
        cmd.Parameters.AddWithValue("@Name", product.Name);
        cmd.Parameters.AddWithValue("@Category", product.Category);
        cmd.Parameters.AddWithValue("@Price", product.Price);
        cmd.Parameters.AddWithValue("@Quantity", product.Quantity);
        cmd.Parameters.AddWithValue("@Description", product.Description);
    }

    private void EnsureConnected()
    {
        if (!IsConnected)
        {
            throw new InvalidOperationException("Database is not connected. Please connect via Database -> Connect first.");
        }
    }

    public void Dispose()
    {
        Disconnect();
        GC.SuppressFinalize(this);
    }
}
