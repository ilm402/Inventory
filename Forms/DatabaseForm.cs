namespace InventoryManagement.Forms;

/// <summary>
/// Modal dialog for configuring an ODBC connection string or DSN.
/// </summary>
public class DatabaseForm : Form
{
    private readonly ComboBox _cboPresets;
    private readonly TextBox _txtConnectionString;

    public string ConnectionString => _txtConnectionString.Text.Trim();

    public DatabaseForm(string currentConnectionString = "")
    {
        Text = "Connect to ODBC Database";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(520, 220);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(14),
            ColumnCount = 2,
            RowCount = 4
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        _cboPresets = new ComboBox
        {
            Dock = DockStyle.Fill,
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        _cboPresets.Items.AddRange(new object[]
        {
            "Custom Connection String",
            "DSN=InventoryDB;",
            "Driver={ODBC Driver 17 for SQL Server};Server=localhost;Database=InventoryDB;Trusted_Connection=Yes;",
            "Driver={Microsoft Access Driver (*.mdb, *.accdb)};Dbq=C:\\path\\to\\Inventory.accdb;",
            "Driver={SQLite3 ODBC Driver};Database=C:\\path\\to\\inventory.db;"
        });
        _cboPresets.SelectedIndex = 0;
        _cboPresets.SelectedIndexChanged += (_, _) =>
        {
            if (_cboPresets.SelectedIndex > 0)
            {
                _txtConnectionString.Text = _cboPresets.SelectedItem?.ToString() ?? string.Empty;
            }
        };

        _txtConnectionString = new TextBox
        {
            Dock = DockStyle.Fill,
            Multiline = true,
            Height = 70,
            ScrollBars = ScrollBars.Vertical,
            Text = string.IsNullOrWhiteSpace(currentConnectionString)
                ? "DSN=InventoryDB;"
                : currentConnectionString
        };

        var lblInfo = new Label
        {
            Text = "Ensure the ODBC driver/DSN is configured in Windows ODBC Data Source Administrator.",
            AutoSize = true,
            ForeColor = SystemColors.GrayText,
            Dock = DockStyle.Fill
        };

        layout.Controls.Add(new Label { Text = "Preset:", Anchor = AnchorStyles.Left, AutoSize = true }, 0, 0);
        layout.Controls.Add(_cboPresets, 1, 0);
        layout.Controls.Add(new Label { Text = "Connection String:", Anchor = AnchorStyles.Left, AutoSize = true }, 0, 1);
        layout.Controls.Add(_txtConnectionString, 1, 1);
        layout.Controls.Add(lblInfo, 1, 2);

        var buttonPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            AutoSize = true
        };
        var btnCancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Width = 85 };
        var btnConnect = new Button { Text = "Connect", Width = 85 };
        btnConnect.Click += (_, _) =>
        {
            if (string.IsNullOrWhiteSpace(_txtConnectionString.Text))
            {
                MessageBox.Show("Please enter an ODBC connection string.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DialogResult = DialogResult.OK;
            Close();
        };

        buttonPanel.Controls.Add(btnCancel);
        buttonPanel.Controls.Add(btnConnect);
        layout.Controls.Add(buttonPanel, 1, 3);

        AcceptButton = btnConnect;
        CancelButton = btnCancel;
        Controls.Add(layout);
    }
}
