using System.ComponentModel;
using InventoryManagement.Models;
using InventoryManagement.Services;

namespace InventoryManagement.Forms;

public enum AppMode
{
    File,
    Database
}

/// <summary>
/// Main application window combining File Mode (JSON) and Database Mode (ODBC).
/// </summary>
public class MainForm : Form
{
    private readonly JsonService _jsonService = new();
    private readonly DatabaseService _databaseService = new();
    private readonly BindingList<Product> _products = new();

    private readonly DataGridView _grid;
    private readonly ToolStripStatusLabel _lblMode;
    private readonly ToolStripStatusLabel _lblSource;
    private readonly ToolStripStatusLabel _lblSummary;

    private AppMode _mode = AppMode.File;
    private string? _currentFilePath;
    private bool _hasUnsavedChanges;

    public MainForm()
    {
        Text = "Inventory Management System";
        Size = new Size(960, 600);
        StartPosition = FormStartPosition.CenterScreen;

        var menuStrip = BuildMenuStrip();
        MainMenuStrip = menuStrip;

        _grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            AutoGenerateColumns = false,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            ReadOnly = true,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            DataSource = _products
        };
        ConfigureGridColumns();
        _grid.CellDoubleClick += (_, _) => EditSelectedProduct();

        var statusStrip = new StatusStrip();
        _lblMode = new ToolStripStatusLabel("Mode: File") { BorderSides = ToolStripStatusLabelBorderSides.Right };
        _lblSource = new ToolStripStatusLabel("File: (New Inventory)") { Spring = true, TextAlign = ContentAlignment.MiddleLeft };
        _lblSummary = new ToolStripStatusLabel("Products: 0 | Total Value: 0.00 €");
        statusStrip.Items.AddRange(new ToolStripItem[] { _lblMode, _lblSource, _lblSummary });

        Controls.Add(_grid);
        Controls.Add(statusStrip);
        Controls.Add(menuStrip);

        FormClosing += OnMainFormClosing;
        UpdateStatusBar();
    }

    private MenuStrip BuildMenuStrip()
    {
        var menu = new MenuStrip();

        // File
        var fileMenu = new ToolStripMenuItem("File");
        fileMenu.DropDownItems.Add("New", null, (_, _) => NewInventory());
        fileMenu.DropDownItems.Add("Open...", null, (_, _) => OpenInventory());
        fileMenu.DropDownItems.Add("Save", null, (_, _) => SaveInventory());
        fileMenu.DropDownItems.Add("Save As...", null, (_, _) => SaveInventoryAs());
        fileMenu.DropDownItems.Add("Close", null, (_, _) => CloseInventory());
        fileMenu.DropDownItems.Add(new ToolStripSeparator());
        fileMenu.DropDownItems.Add("Exit", null, (_, _) => Close());

        // Database
        var dbMenu = new ToolStripMenuItem("Database");
        dbMenu.DropDownItems.Add("Connect...", null, (_, _) => ConnectDatabase());
        dbMenu.DropDownItems.Add("Disconnect", null, (_, _) => DisconnectDatabase());
        dbMenu.DropDownItems.Add("Load Products", null, (_, _) => LoadProductsFromDatabase());
        dbMenu.DropDownItems.Add(new ToolStripSeparator());
        dbMenu.DropDownItems.Add("Import Current List to Database", null, (_, _) => ImportCurrentToDatabase());
        dbMenu.DropDownItems.Add("Export Database to JSON...", null, (_, _) => ExportDatabaseToJson());

        // Products
        var productsMenu = new ToolStripMenuItem("Products");
        productsMenu.DropDownItems.Add("Add Product...", null, (_, _) => AddProduct());
        productsMenu.DropDownItems.Add("Edit Product...", null, (_, _) => EditSelectedProduct());
        productsMenu.DropDownItems.Add("Delete Product", null, (_, _) => DeleteSelectedProduct());

        // Reports
        var reportsMenu = new ToolStripMenuItem("Reports");
        reportsMenu.DropDownItems.Add("View Inventory", null, (_, _) => ViewInventorySummary());
        reportsMenu.DropDownItems.Add("Show Charts", null, (_, _) => ShowCharts());

        // Help
        var helpMenu = new ToolStripMenuItem("Help");
        helpMenu.DropDownItems.Add("About", null, (_, _) => ShowAbout());

        menu.Items.AddRange(new ToolStripItem[] { fileMenu, dbMenu, productsMenu, reportsMenu, helpMenu });
        return menu;
    }

    private void ConfigureGridColumns()
    {
        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(Product.ProductID), HeaderText = "ID", FillWeight = 10 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(Product.Name), HeaderText = "Name", FillWeight = 22 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(Product.Category), HeaderText = "Category", FillWeight = 18 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(Product.Price),
            HeaderText = "Price (€)",
            FillWeight = 12,
            DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" }
        });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(Product.Quantity), HeaderText = "Quantity", FillWeight = 12 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(Product.Description), HeaderText = "Description", FillWeight = 26 });
    }

    // --- File Mode Actions ---

    private void NewInventory()
    {
        if (!ConfirmDiscardUnsaved()) return;

        _mode = AppMode.File;
        _currentFilePath = null;
        _hasUnsavedChanges = false;
        ReplaceProducts(Enumerable.Empty<Product>());
        UpdateStatusBar();
    }

    private void OpenInventory()
    {
        if (!ConfirmDiscardUnsaved()) return;

        using var dialog = new OpenFileDialog
        {
            Filter = "JSON Files (*.json)|*.json|All Files (*.*)|*.*",
            Title = "Open Inventory JSON"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            var loaded = _jsonService.LoadFromFile(dialog.FileName);
            _mode = AppMode.File;
            _currentFilePath = dialog.FileName;
            _hasUnsavedChanges = false;
            ReplaceProducts(loaded);
            UpdateStatusBar();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to open file:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private bool SaveInventory()
    {
        if (string.IsNullOrEmpty(_currentFilePath))
        {
            return SaveInventoryAs();
        }

        try
        {
            _jsonService.SaveToFile(_currentFilePath, _products);
            _hasUnsavedChanges = false;
            UpdateStatusBar();
            return true;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to save file:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }
    }

    private bool SaveInventoryAs()
    {
        using var dialog = new SaveFileDialog
        {
            Filter = "JSON Files (*.json)|*.json|All Files (*.*)|*.*",
            Title = "Save Inventory As",
            FileName = "inventory.json"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK) return false;

        _currentFilePath = dialog.FileName;
        return SaveInventory();
    }

    private void CloseInventory()
    {
        if (!ConfirmDiscardUnsaved()) return;

        _currentFilePath = null;
        _hasUnsavedChanges = false;
        ReplaceProducts(Enumerable.Empty<Product>());
        UpdateStatusBar();
    }

    // --- Database Mode Actions ---

    private void ConnectDatabase()
    {
        using var dialog = new DatabaseForm(_databaseService.ConnectionString);
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            _databaseService.Connect(dialog.ConnectionString);
            _mode = AppMode.Database;
            UpdateStatusBar();
            MessageBox.Show("Connected to ODBC database successfully.", "Database", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Connection failed:\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void DisconnectDatabase()
    {
        _databaseService.Disconnect();
        _mode = AppMode.File;
        UpdateStatusBar();
        MessageBox.Show("Disconnected from database. Switched to File Mode.", "Database", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void LoadProductsFromDatabase()
    {
        if (!_databaseService.IsConnected)
        {
            MessageBox.Show("Please connect to a database first (Database -> Connect).", "Database", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            var items = _databaseService.GetAllProducts();
            _mode = AppMode.Database;
            _hasUnsavedChanges = false;
            ReplaceProducts(items);
            UpdateStatusBar();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to load products:\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ImportCurrentToDatabase()
    {
        if (!_databaseService.IsConnected)
        {
            MessageBox.Show("Please connect to a database first (Database -> Connect).", "Database", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (_products.Count == 0)
        {
            MessageBox.Show("There are no products in the current list to import.", "Import", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        try
        {
            int count = _databaseService.ImportProducts(_products);
            MessageBox.Show($"Imported/updated {count} product(s) into the database.", "Import Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Import failed:\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ExportDatabaseToJson()
    {
        if (!_databaseService.IsConnected)
        {
            MessageBox.Show("Please connect to a database first (Database -> Connect).", "Database", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Filter = "JSON Files (*.json)|*.json|All Files (*.*)|*.*",
            Title = "Export Database Products to JSON",
            FileName = "database_export.json"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            var items = _databaseService.GetAllProducts();
            _jsonService.SaveToFile(dialog.FileName, items);
            MessageBox.Show($"Exported {items.Count} product(s) to JSON.", "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Export failed:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // --- Product CRUD Actions ---

    private void AddProduct()
    {
        int nextId = _products.Count == 0 ? 1 : _products.Max(p => p.ProductID) + 1;
        using var dialog = new ProductForm(suggestedId: nextId);
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        var newProduct = dialog.ProductData;
        if (_products.Any(p => p.ProductID == newProduct.ProductID))
        {
            MessageBox.Show($"A product with ID {newProduct.ProductID} already exists.", "Duplicate ID", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            if (_mode == AppMode.Database && _databaseService.IsConnected)
            {
                _databaseService.InsertProduct(newProduct);
            }
            else
            {
                _hasUnsavedChanges = true;
            }

            _products.Add(newProduct);
            UpdateStatusBar();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to add product:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void EditSelectedProduct()
    {
        if (_grid.CurrentRow?.DataBoundItem is not Product selected)
        {
            MessageBox.Show("Please select a product to edit.", "Products", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var dialog = new ProductForm(selected);
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        var updated = dialog.ProductData;
        try
        {
            if (_mode == AppMode.Database && _databaseService.IsConnected)
            {
                _databaseService.UpdateProduct(updated);
            }
            else
            {
                _hasUnsavedChanges = true;
            }

            int index = _products.IndexOf(selected);
            if (index >= 0)
            {
                _products[index] = updated;
            }
            UpdateStatusBar();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to update product:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void DeleteSelectedProduct()
    {
        if (_grid.CurrentRow?.DataBoundItem is not Product selected)
        {
            MessageBox.Show("Please select a product to delete.", "Products", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var confirm = MessageBox.Show(
            $"Delete '{selected.Name}' (ID: {selected.ProductID})?",
            "Confirm Delete",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirm != DialogResult.Yes) return;

        try
        {
            if (_mode == AppMode.Database && _databaseService.IsConnected)
            {
                _databaseService.DeleteProduct(selected.ProductID);
            }
            else
            {
                _hasUnsavedChanges = true;
            }

            _products.Remove(selected);
            UpdateStatusBar();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to delete product:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // --- Reports & Help ---

    private void ViewInventorySummary()
    {
        int totalItems = _products.Sum(p => p.Quantity);
        decimal totalValue = _products.Sum(p => p.Price * p.Quantity);
        int categories = _products.Select(p => p.Category).Distinct(StringComparer.OrdinalIgnoreCase).Count();

        MessageBox.Show(
            $"Mode: {_mode}\n" +
            $"Distinct Products: {_products.Count}\n" +
            $"Categories: {categories}\n" +
            $"Total Units in Stock: {totalItems}\n" +
            $"Total Inventory Value: {totalValue:N2} €",
            "Inventory Summary",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    private void ShowCharts()
    {
        using var charts = new ChartsForm(_products);
        charts.ShowDialog(this);
    }

    private static void ShowAbout()
    {
        MessageBox.Show(
            "Inventory Management System\n\n" +
            "Windows Forms C# application supporting:\n" +
            "- File Mode (JSON serialization with System.Text.Json)\n" +
            "- Database Mode (ODBC CRUD operations)\n" +
            "- Import/Export between JSON and ODBC",
            "About",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    // --- Helpers ---

    private void ReplaceProducts(IEnumerable<Product> items)
    {
        _products.RaiseListChangedEvents = false;
        _products.Clear();
        foreach (var item in items)
        {
            _products.Add(item);
        }
        _products.RaiseListChangedEvents = true;
        _products.ResetBindings();
    }

    private void UpdateStatusBar()
    {
        _lblMode.Text = _mode == AppMode.Database ? "Mode: Database (ODBC)" : "Mode: File (JSON)";

        if (_mode == AppMode.Database)
        {
            _lblSource.Text = _databaseService.IsConnected
                ? $"Connected: {_databaseService.ConnectionString}"
                : "Disconnected";
        }
        else
        {
            string fileName = string.IsNullOrEmpty(_currentFilePath)
                ? "(New Inventory)"
                : Path.GetFileName(_currentFilePath);
            _lblSource.Text = _hasUnsavedChanges ? $"File: {fileName} *" : $"File: {fileName}";
        }

        decimal totalValue = _products.Sum(p => p.Price * p.Quantity);
        _lblSummary.Text = $"Products: {_products.Count} | Total Value: {totalValue:N2} €";
    }

    private bool ConfirmDiscardUnsaved()
    {
        if (_mode != AppMode.File || !_hasUnsavedChanges) return true;

        var result = MessageBox.Show(
            "You have unsaved changes in File Mode. Save before continuing?",
            "Unsaved Changes",
            MessageBoxButtons.YesNoCancel,
            MessageBoxIcon.Question);

        return result switch
        {
            DialogResult.Yes => SaveInventory(),
            DialogResult.No => true,
            _ => false
        };
    }

    private void OnMainFormClosing(object? sender, FormClosingEventArgs e)
    {
        if (!ConfirmDiscardUnsaved())
        {
            e.Cancel = true;
            return;
        }
        _databaseService.Dispose();
    }
}
