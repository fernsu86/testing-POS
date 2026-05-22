using System.Globalization;
using System.Windows.Forms;

namespace POSApp;

public class InventoryForm : Form
{
    private readonly List<Product> products;
    private readonly DataGridView dgvInventory;
    private readonly TextBox txtSearch;
    private readonly Button btnAdd;
    private readonly Button btnRemove;
    private readonly Button btnSave;
    private readonly Button btnClose;

    public InventoryForm(List<Product> products)
    {
        this.products = products;

        Text = "Inventory Management";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new System.Drawing.Size(860, 520);
        Font = new System.Drawing.Font("Segoe UI", 10F);

        var lblSearch = new Label
        {
            Text = "Search product code or name:",
            Location = new System.Drawing.Point(16, 14),
            AutoSize = true
        };

        txtSearch = new TextBox
        {
            Location = new System.Drawing.Point(20, 38),
            Size = new System.Drawing.Size(560, 25)
        };
        txtSearch.TextChanged += TxtSearch_TextChanged;

        btnAdd = new Button
        {
            Text = "Add Product",
            Location = new System.Drawing.Point(600, 34),
            Size = new System.Drawing.Size(120, 30)
        };
        btnAdd.Click += BtnAdd_Click;

        btnRemove = new Button
        {
            Text = "Remove Selected",
            Location = new System.Drawing.Point(730, 34),
            Size = new System.Drawing.Size(120, 30)
        };
        btnRemove.Click += BtnRemove_Click;

        dgvInventory = new DataGridView
        {
            Location = new System.Drawing.Point(20, 80),
            Size = new System.Drawing.Size(830, 340),
            AllowUserToAddRows = false,
            ReadOnly = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            RowHeadersVisible = false
        };

        dgvInventory.Columns.Add("Code", "Code");
        dgvInventory.Columns.Add("Name", "Name");
        dgvInventory.Columns.Add("Unit", "Unit");
        dgvInventory.Columns.Add("UnitPrice", "Unit Price");

        dgvInventory.Columns["UnitPrice"]!.DefaultCellStyle.Format = "N2";

        btnSave = new Button
        {
            Text = "Save",
            Location = new System.Drawing.Point(600, 440),
            Size = new System.Drawing.Size(120, 35)
        };
        btnSave.Click += BtnSave_Click;

        btnClose = new Button
        {
            Text = "Close",
            Location = new System.Drawing.Point(730, 440),
            Size = new System.Drawing.Size(120, 35)
        };
        btnClose.Click += (sender, e) => Close();

        Controls.Add(lblSearch);
        Controls.Add(txtSearch);
        Controls.Add(btnAdd);
        Controls.Add(btnRemove);
        Controls.Add(dgvInventory);
        Controls.Add(btnSave);
        Controls.Add(btnClose);

        LoadInventory();
    }

    private void LoadInventory()
    {
        dgvInventory.Rows.Clear();
        foreach (var product in products)
        {
            dgvInventory.Rows.Add(product.Code, product.Name, product.Unit, product.UnitPrice);
        }
    }

    private void TxtSearch_TextChanged(object? sender, EventArgs e)
    {
        var query = txtSearch.Text.Trim();
        foreach (DataGridViewRow row in dgvInventory.Rows)
        {
            var code = row.Cells[0].Value?.ToString() ?? string.Empty;
            var name = row.Cells[1].Value?.ToString() ?? string.Empty;
            row.Visible = string.IsNullOrEmpty(query) ||
                          code.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                          name.Contains(query, StringComparison.OrdinalIgnoreCase);
        }
    }

    private void BtnAdd_Click(object? sender, EventArgs e)
    {
        dgvInventory.Rows.Add(string.Empty, string.Empty, string.Empty, 0m);
    }

    private void BtnRemove_Click(object? sender, EventArgs e)
    {
        if (dgvInventory.SelectedRows.Count == 0)
            return;

        dgvInventory.Rows.RemoveAt(dgvInventory.SelectedRows[0].Index);
    }

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        var updatedProducts = new List<Product>();
        foreach (DataGridViewRow row in dgvInventory.Rows)
        {
            var code = (row.Cells[0].Value?.ToString() ?? string.Empty).Trim();
            var name = (row.Cells[1].Value?.ToString() ?? string.Empty).Trim();
            var unit = (row.Cells[2].Value?.ToString() ?? string.Empty).Trim();
            var priceText = (row.Cells[3].Value?.ToString() ?? string.Empty).Trim();

            if (string.IsNullOrEmpty(code) || string.IsNullOrEmpty(name) || string.IsNullOrEmpty(unit) ||
                !decimal.TryParse(priceText, NumberStyles.Number, CultureInfo.InvariantCulture, out var price))
            {
                MessageBox.Show("Please fill all fields correctly before saving.", "Inventory", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            updatedProducts.Add(new Product(code, name, unit, price));
        }

        products.Clear();
        products.AddRange(updatedProducts);
        DialogResult = DialogResult.OK;
        Close();
    }
}
