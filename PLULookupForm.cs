using System.Windows.Forms;

namespace POSApp;

public class PLULookupForm : Form
{
    private readonly List<Product> products;
    private readonly DataGridView dgvLookup;
    private readonly TextBox txtSearch;
    private readonly Button btnSelect;
    private readonly Button btnClose;

    public string SelectedProductCode = string.Empty;

    public PLULookupForm(List<Product> products)
    {
        this.products = products;

        Text = "PLU Lookup";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new System.Drawing.Size(760, 460);
        Font = new System.Drawing.Font("Segoe UI", 10F);

        var lblSearch = new Label
        {
            Text = "Search code or name:",
            Location = new System.Drawing.Point(16, 14),
            AutoSize = true
        };

        txtSearch = new TextBox
        {
            Location = new System.Drawing.Point(20, 38),
            Size = new System.Drawing.Size(520, 25)
        };
        txtSearch.TextChanged += TxtSearch_TextChanged;

        dgvLookup = new DataGridView
        {
            Location = new System.Drawing.Point(20, 80),
            Size = new System.Drawing.Size(720, 320),
            AllowUserToAddRows = false,
            ReadOnly = true,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            RowHeadersVisible = false
        };

        dgvLookup.Columns.Add("Code", "Code");
        dgvLookup.Columns.Add("Name", "Name");
        dgvLookup.Columns.Add("Unit", "Unit");
        dgvLookup.Columns.Add("UnitPrice", "Unit Price");

        dgvLookup.Columns["UnitPrice"]!.DefaultCellStyle.Format = "N2";
        dgvLookup.DoubleClick += DgvLookup_DoubleClick;

        btnSelect = new Button
        {
            Text = "Select",
            Location = new System.Drawing.Point(520, 410),
            Size = new System.Drawing.Size(110, 35)
        };
        btnSelect.Click += BtnSelect_Click;

        btnClose = new Button
        {
            Text = "Close",
            Location = new System.Drawing.Point(640, 410),
            Size = new System.Drawing.Size(100, 35)
        };
        btnClose.Click += (sender, e) => Close();

        Controls.Add(lblSearch);
        Controls.Add(txtSearch);
        Controls.Add(dgvLookup);
        Controls.Add(btnSelect);
        Controls.Add(btnClose);

        LoadLookup();
    }

    private void LoadLookup()
    {
        dgvLookup.Rows.Clear();

        foreach (var product in products)
        {
            dgvLookup.Rows.Add(product.Code, product.Name, product.Unit, product.UnitPrice);
        }
    }

    private void TxtSearch_TextChanged(object? sender, EventArgs e)
    {
        var query = txtSearch!.Text.Trim();
        foreach (DataGridViewRow row in dgvLookup.Rows)
        {
            var code = row.Cells[0].Value?.ToString() ?? string.Empty;
            var name = row.Cells[1].Value?.ToString() ?? string.Empty;
            row.Visible = string.IsNullOrEmpty(query) ||
                          code.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                          name.Contains(query, StringComparison.OrdinalIgnoreCase);
        }
    }

    private void BtnSelect_Click(object? sender, EventArgs e)
    {
        if (dgvLookup.SelectedRows.Count == 0)
            return;

        SelectedProductCode = dgvLookup!.SelectedRows[0].Cells[0].Value?.ToString() ?? string.Empty;
        if (!string.IsNullOrEmpty(SelectedProductCode))
        {
            DialogResult = DialogResult.OK;
            Close();
        }
    }

    private void DgvLookup_DoubleClick(object? sender, EventArgs e)
    {
        BtnSelect_Click(sender, e);
    }
}
