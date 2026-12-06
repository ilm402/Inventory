using InventoryManagement.Models;

namespace InventoryManagement.Forms;

/// <summary>
/// Displays bar charts summarizing inventory quantity and total value by category.
/// </summary>
public class ChartsForm : Form
{
    private readonly List<(string Category, int TotalQuantity, decimal TotalValue)> _summary;

    public ChartsForm(IEnumerable<Product> products)
    {
        Text = "Inventory Charts";
        Size = new Size(760, 480);
        StartPosition = FormStartPosition.CenterParent;
        DoubleBuffered = true;

        _summary = products
            .GroupBy(p => string.IsNullOrWhiteSpace(p.Category) ? "Uncategorized" : p.Category)
            .Select(g => (
                Category: g.Key,
                TotalQuantity: g.Sum(p => p.Quantity),
                TotalValue: g.Sum(p => p.Price * p.Quantity)
            ))
            .OrderByDescending(x => x.TotalQuantity)
            .ToList();

        var panel = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
        panel.Paint += OnChartPaint;
        panel.Resize += (_, _) => panel.Invalidate();
        Controls.Add(panel);
    }

    private void OnChartPaint(object? sender, PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

        if (_summary.Count == 0)
        {
            using var emptyFont = new Font("Segoe UI", 12f);
            g.DrawString("No products to display.", emptyFont, Brushes.Gray, 30, 30);
            return;
        }

        var bounds = ((Control)sender!).ClientRectangle;
        int halfWidth = bounds.Width / 2;

        DrawBarChart(
            g,
            new Rectangle(20, 20, halfWidth - 30, bounds.Height - 40),
            "Stock Quantity by Category",
            _summary.Select(s => (s.Category, (double)s.TotalQuantity, s.TotalQuantity.ToString("N0"))).ToList(),
            Color.SteelBlue);

        DrawBarChart(
            g,
            new Rectangle(halfWidth + 10, 20, halfWidth - 30, bounds.Height - 40),
            "Inventory Value (€) by Category",
            _summary.Select(s => (s.Category, (double)s.TotalValue, $"{s.TotalValue:N2} €")).ToList(),
            Color.SeaGreen);
    }

    private static void DrawBarChart(
        Graphics g,
        Rectangle area,
        string title,
        List<(string Label, double Value, string ValueText)> items,
        Color barColor)
    {
        using var titleFont = new Font("Segoe UI", 11f, FontStyle.Bold);
        using var labelFont = new Font("Segoe UI", 9f);
        using var barBrush = new SolidBrush(barColor);

        g.DrawString(title, titleFont, Brushes.Black, area.Left, area.Top);

        int chartTop = area.Top + 35;
        int chartBottom = area.Bottom - 40;
        int chartHeight = Math.Max(40, chartBottom - chartTop);
        double maxVal = Math.Max(1, items.Max(i => i.Value));

        int slotWidth = Math.Max(30, area.Width / items.Count);
        int barWidth = Math.Min(60, Math.Max(16, slotWidth - 16));

        for (int i = 0; i < items.Count; i++)
        {
            var item = items[i];
            int barHeight = (int)(item.Value / maxVal * chartHeight);
            int x = area.Left + i * slotWidth + (slotWidth - barWidth) / 2;
            int y = chartBottom - barHeight;

            g.FillRectangle(barBrush, x, y, barWidth, barHeight);
            g.DrawString(item.ValueText, labelFont, Brushes.Black, x, Math.Max(chartTop - 16, y - 18));

            string shortLabel = item.Label.Length > 10 ? item.Label[..10] + "…" : item.Label;
            g.DrawString(shortLabel, labelFont, Brushes.DimGray, x, chartBottom + 6);
        }

        g.DrawLine(Pens.Gray, area.Left, chartBottom, area.Right, chartBottom);
    }
}
