using InventoryManagement.Models;

namespace InventoryManagement.Forms;

/// <summary>
/// Modal dialog for adding or editing a Product.
/// </summary>
public class ProductForm : Form
{
    private readonly NumericUpDown _numId;
    private readonly TextBox _txtName;
    private readonly TextBox _txtCategory;
    private readonly NumericUpDown _numPrice;
    private readonly NumericUpDown _numQuantity;
    private readonly TextBox _txtDescription;

    public Product ProductData { get; private set; }

    public ProductForm(Product? existing = null, int suggestedId = 1)
    {
        bool isEdit = existing != null;
        ProductData = existing?.Clone() ?? new Product { ProductID = suggestedId };

        Text = isEdit ? "Edit Product" : "Add Product";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(400, 340);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(14),
            ColumnCount = 2,
            RowCount = 7
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        _numId = new NumericUpDown
        {
            Dock = DockStyle.Fill,
            Minimum = 1,
            Maximum = 999999,
            Value = Math.Max(1, ProductData.ProductID),
            Enabled = !isEdit
        };
        _txtName = new TextBox { Dock = DockStyle.Fill, Text = ProductData.Name };
        _txtCategory = new TextBox { Dock = DockStyle.Fill, Text = ProductData.Category };
        _numPrice = new NumericUpDown
        {
            Dock = DockStyle.Fill,
            DecimalPlaces = 2,
            Minimum = 0,
            Maximum = 1000000,
            Value = Math.Max(0, ProductData.Price)
        };
        _numQuantity = new NumericUpDown
        {
            Dock = DockStyle.Fill,
            Minimum = 0,
            Maximum = 1000000,
            Value = Math.Max(0, ProductData.Quantity)
        };
        _txtDescription = new TextBox
        {
            Dock = DockStyle.Fill,
            Multiline = true,
            Height = 70,
            ScrollBars = ScrollBars.Vertical,
            Text = ProductData.Description
        };

        AddRow(layout, 0, "Product ID:", _numId);
        AddRow(layout, 1, "Name:", _txtName);
        AddRow(layout, 2, "Category:", _txtCategory);
        AddRow(layout, 3, "Price (€):", _numPrice);
        AddRow(layout, 4, "Quantity:", _numQuantity);
        AddRow(layout, 5, "Description:", _txtDescription);

        var buttonPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            AutoSize = true
        };
        var btnCancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Width = 85 };
        var btnSave = new Button { Text = "Save", Width = 85 };
        btnSave.Click += OnSaveClick;

        buttonPanel.Controls.Add(btnCancel);
        buttonPanel.Controls.Add(btnSave);

        layout.Controls.Add(buttonPanel, 1, 6);

        AcceptButton = btnSave;
        CancelButton = btnCancel;
        Controls.Add(layout);
    }

    private static void AddRow(TableLayoutPanel panel, int row, string labelText, Control input)
    {
        var label = new Label
        {
            Text = labelText,
            Anchor = AnchorStyles.Left,
            AutoSize = true
        };
        panel.Controls.Add(label, 0, row);
        panel.Controls.Add(input, 1, row);
    }

    private void OnSaveClick(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_txtName.Text))
        {
            MessageBox.Show("Product Name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _txtName.Focus();
            return;
        }

        if (string.IsNullOrWhiteSpace(_txtCategory.Text))
        {
            MessageBox.Show("Category is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _txtCategory.Focus();
            return;
        }

        ProductData = new Product
        {
            ProductID = (int)_numId.Value,
            Name = _txtName.Text.Trim(),
            Category = _txtCategory.Text.Trim(),
            Price = _numPrice.Value,
            Quantity = (int)_numQuantity.Value,
            Description = _txtDescription.Text.Trim()
        };

        DialogResult = DialogResult.OK;
        Close();
    }
}
