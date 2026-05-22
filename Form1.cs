using System.Globalization;
using System.Linq;

namespace POSApp;

public partial class Form1 : Form
{
    private readonly List<Product> products;

    public Form1()
    {
        InitializeComponent();

        products = new List<Product>
        {
            new("CHKD", "CHICKEN DRUMSTICK", "KG", 210m),
            new("PORK", "PORK PIERNA", "KG", 300m),
            new("CCH", "CORNETTO CHOCOLATE 110ML", "PCS", 28m),
            new("CCN", "cornetto cookies n cream 110ml", "PCS", 28m),
            new("CVN", "CORNETTO VANILLA 110ML", "PCS", 28m),
        };

        lblReceiptNumber.Text = "Receipt Number = 000000001003723";
        SetupSaleGrid();
        UpdateProductSuggestions();
        UpdateTotal();

        txtCommand!.TextChanged += TxtCommand_TextChanged;
        lstProductSuggestions!.DoubleClick += LstProductSuggestions_DoubleClick;
        lstProductSuggestions.KeyDown += LstProductSuggestions_KeyDown;

        txtCommand.Focus();
    }

    private void SetupSaleGrid()
    {
        dgvSaleItems.Columns.Clear();
        dgvSaleItems.AllowUserToAddRows = false;
        dgvSaleItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvSaleItems.MultiSelect = false;

        dgvSaleItems.Columns.Add("Qty", "QTY");
        dgvSaleItems.Columns.Add("Unit", "Unit");
        dgvSaleItems.Columns.Add("Product", "Product");
        dgvSaleItems.Columns.Add("Promo", "Promo");
        dgvSaleItems.Columns.Add("UnitPrice", "Unit Price");
        dgvSaleItems.Columns.Add("Discount", "Discount");
        dgvSaleItems.Columns.Add("Total", "Total");

        foreach (DataGridViewColumn column in dgvSaleItems.Columns)
        {
            column.ReadOnly = true;
            column.SortMode = DataGridViewColumnSortMode.NotSortable;
        }

        dgvSaleItems.Columns["Qty"]!.ReadOnly = false;
        dgvSaleItems.Columns["Discount"]!.ReadOnly = false;
        dgvSaleItems.Columns["UnitPrice"]!.DefaultCellStyle.Format = "N2";
        dgvSaleItems.Columns["Discount"]!.DefaultCellStyle.Format = "N2";
        dgvSaleItems.Columns["Total"]!.DefaultCellStyle.Format = "N2";
        dgvSaleItems.CellEndEdit += DgvSaleItems_CellEndEdit;
    }

    private void DgvSaleItems_CellEndEdit(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0)
            return;

        var row = dgvSaleItems.Rows[e.RowIndex];
        if (decimal.TryParse(row.Cells["Qty"].Value?.ToString(), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal qty) &&
            decimal.TryParse(row.Cells["Discount"].Value?.ToString(), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal discount) &&
            decimal.TryParse(row.Cells["UnitPrice"].Value?.ToString(), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal price))
        {
            row.Cells["Qty"].Value = qty;
            row.Cells["Discount"].Value = discount;
            row.Cells["Total"].Value = Math.Max(0, qty * price - discount);
        }

        UpdateTotal();
    }

    private void btnAddItem_Click(object sender, EventArgs e) => AddCommandItem();

    private void btnClear_Click(object sender, EventArgs e)
    {
        dgvSaleItems.Rows.Clear();
        UpdateTotal();
    }

    private void txtCommand_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            AddCommandItem();
            e.Handled = true;
            e.SuppressKeyPress = true;
        }
    }

    private void AddCommandItem()
    {
        var text = txtCommand.Text.Trim();
        if (string.IsNullOrEmpty(text))
            return;

        decimal quantity = 1;
        string query = text;
        var parts = text.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 2 && decimal.TryParse(parts[0], NumberStyles.Number, CultureInfo.InvariantCulture, out decimal qty))
        {
            quantity = qty;
            query = parts[1];
        }

        var product = products.FirstOrDefault(p => string.Equals(p.Code, query, StringComparison.OrdinalIgnoreCase) ||
                                                   p.Name.Contains(query, StringComparison.OrdinalIgnoreCase));
        if (product == null)
        {
            MessageBox.Show($"Product not found: {query}", "POS", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtCommand.SelectAll();
            return;
        }

        var existing = dgvSaleItems.Rows.Cast<DataGridViewRow>()
            .FirstOrDefault(r => string.Equals(r.Cells["Product"].Value?.ToString(), product.Name, StringComparison.OrdinalIgnoreCase));

        if (existing != null)
        {
            var currentQty = Convert.ToDecimal(existing.Cells["Qty"].Value, CultureInfo.InvariantCulture);
            existing.Cells["Qty"].Value = currentQty + quantity;
            existing.Cells["Total"].Value = (currentQty + quantity) * product.UnitPrice - Convert.ToDecimal(existing.Cells["Discount"].Value, CultureInfo.InvariantCulture);
        }
        else
        {
            dgvSaleItems.Rows.Add(quantity, product.Unit, product.Name, string.Empty, product.UnitPrice, 0m, quantity * product.UnitPrice);
        }

        txtCommand.Clear();
        txtCommand.Focus();
        UpdateProductSuggestions();
        UpdateTotal();
    }

    private void UpdateProductSuggestions()
    {
        var query = txtCommand.Text.Trim();
        var suggestions = string.IsNullOrEmpty(query)
            ? products.Take(8)
            : products.Where(p => p.Code.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                                  p.Name.Contains(query, StringComparison.OrdinalIgnoreCase)).Take(8);

        lstProductSuggestions.BeginUpdate();
        lstProductSuggestions.Items.Clear();
        foreach (var product in suggestions)
        {
            lstProductSuggestions.Items.Add(product);
        }
        lstProductSuggestions.EndUpdate();
        lstProductSuggestions.Visible = lstProductSuggestions.Items.Count > 0;
    }

    private void UseSelectedSuggestion()
    {
        if (lstProductSuggestions.SelectedItem is Product product)
        {
            txtCommand.Text = product.Code;
            txtCommand.SelectionStart = txtCommand.Text.Length;
            txtCommand.Focus();
        }
    }

    private void TxtCommand_TextChanged(object? sender, EventArgs e)
    {
        UpdateProductSuggestions();
    }

    private void LstProductSuggestions_DoubleClick(object? sender, EventArgs e)
    {
        UseSelectedSuggestion();
    }

    private void LstProductSuggestions_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            UseSelectedSuggestion();
            e.Handled = true;
            e.SuppressKeyPress = true;
        }
    }

    private void btnPLU_Click(object? sender, EventArgs e)
    {
        using var form = new PLULookupForm(products);
        if (form.ShowDialog(this) == DialogResult.OK && !string.IsNullOrEmpty(form.SelectedProductCode))
        {
            txtCommand.Text = form.SelectedProductCode;
            txtCommand.SelectionStart = txtCommand.Text.Length;
            txtCommand.Focus();
            UpdateProductSuggestions();
        }
    }

    private void btnManageProducts_Click(object? sender, EventArgs e)
    {
        using var form = new InventoryForm(products);
        if (form.ShowDialog(this) == DialogResult.OK)
        {
            UpdateProductSuggestions();
            UpdateTotal();
        }
    }

    private void btnRemoveItem_Click(object? sender, EventArgs e)
    {
        if (dgvSaleItems.SelectedRows.Count == 0)
            return;

        dgvSaleItems.Rows.RemoveAt(dgvSaleItems.SelectedRows[0].Index);
        UpdateTotal();
    }

    private void UpdateTotal()
    {
        decimal total = 0;
        foreach (DataGridViewRow row in dgvSaleItems.Rows)
        {
            if (decimal.TryParse(row.Cells["Total"].Value?.ToString(), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal rowTotal))
                total += rowTotal;
        }

        lblTotalAmount.Text = total.ToString("N2");
    }

}
