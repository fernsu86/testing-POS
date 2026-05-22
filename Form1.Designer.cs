namespace POSApp;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;
    private System.Windows.Forms.Panel panelHeader;
    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.Label lblReceiptNumber;
    private System.Windows.Forms.DataGridView dgvSaleItems;
    private System.Windows.Forms.Panel panelBottom;
    private System.Windows.Forms.Label lblCommand;
    private System.Windows.Forms.TextBox txtCommand;
    private System.Windows.Forms.Button btnAddItem;
    private System.Windows.Forms.Button btnClear;
    private System.Windows.Forms.Label lblTotal;
    private System.Windows.Forms.Label lblTotalAmount;
    private System.Windows.Forms.FlowLayoutPanel panelFunctions;
    private System.Windows.Forms.Button btnOption;
    private System.Windows.Forms.Button btnPLU;
    private System.Windows.Forms.Button btnPrice;
    private System.Windows.Forms.Button btnUOM;
    private System.Windows.Forms.Button btnDiscount;
    private System.Windows.Forms.Button btnSummary;
    private System.Windows.Forms.Button btnFranking;
    private System.Windows.Forms.Button btnQuantity;
    private System.Windows.Forms.Button btnOpenDrawer;
    private System.Windows.Forms.Button btnRemoveItem;
    private System.Windows.Forms.Button btnManageProducts;
    private System.Windows.Forms.ListBox lstProductSuggestions;
    private System.Windows.Forms.Label lblHelp;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        this.panelHeader = new System.Windows.Forms.Panel();
        this.lblReceiptNumber = new System.Windows.Forms.Label();
        this.lblTitle = new System.Windows.Forms.Label();
        this.dgvSaleItems = new System.Windows.Forms.DataGridView();
        this.panelBottom = new System.Windows.Forms.Panel();
        this.lblHelp = new System.Windows.Forms.Label();
        this.lblTotalAmount = new System.Windows.Forms.Label();
        this.lblTotal = new System.Windows.Forms.Label();
        this.btnClear = new System.Windows.Forms.Button();
        this.btnAddItem = new System.Windows.Forms.Button();
        this.txtCommand = new System.Windows.Forms.TextBox();
        this.lblCommand = new System.Windows.Forms.Label();
        this.panelFunctions = new System.Windows.Forms.FlowLayoutPanel();
        this.btnOption = new System.Windows.Forms.Button();
        this.btnPLU = new System.Windows.Forms.Button();
        this.btnManageProducts = new System.Windows.Forms.Button();
        this.btnPrice = new System.Windows.Forms.Button();
        this.btnUOM = new System.Windows.Forms.Button();
        this.btnDiscount = new System.Windows.Forms.Button();
        this.btnSummary = new System.Windows.Forms.Button();
        this.btnFranking = new System.Windows.Forms.Button();
        this.btnQuantity = new System.Windows.Forms.Button();
        this.btnOpenDrawer = new System.Windows.Forms.Button();
        this.btnRemoveItem = new System.Windows.Forms.Button();
        this.lstProductSuggestions = new System.Windows.Forms.ListBox();
        this.panelHeader.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvSaleItems)).BeginInit();
        this.panelBottom.SuspendLayout();
        this.panelFunctions.SuspendLayout();
        this.SuspendLayout();
        // 
        // panelHeader
        // 
        this.panelHeader.BackColor = System.Drawing.Color.MidnightBlue;
        this.panelHeader.Controls.Add(this.lblReceiptNumber);
        this.panelHeader.Controls.Add(this.lblTitle);
        this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
        this.panelHeader.Location = new System.Drawing.Point(0, 0);
        this.panelHeader.Name = "panelHeader";
        this.panelHeader.Size = new System.Drawing.Size(1400, 90);
        this.panelHeader.TabIndex = 0;
        // 
        // lblReceiptNumber
        // 
        this.lblReceiptNumber.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
        this.lblReceiptNumber.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblReceiptNumber.ForeColor = System.Drawing.Color.WhiteSmoke;
        this.lblReceiptNumber.Location = new System.Drawing.Point(860, 40);
        this.lblReceiptNumber.Name = "lblReceiptNumber";
        this.lblReceiptNumber.Size = new System.Drawing.Size(520, 30);
        this.lblReceiptNumber.TabIndex = 1;
        this.lblReceiptNumber.Text = "Receipt Number = 000000000000000";
        this.lblReceiptNumber.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        // 
        // lblTitle
        // 
        this.lblTitle.AutoSize = true;
        this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblTitle.ForeColor = System.Drawing.Color.White;
        this.lblTitle.Location = new System.Drawing.Point(20, 20);
        this.lblTitle.Name = "lblTitle";
        this.lblTitle.Size = new System.Drawing.Size(193, 45);
        this.lblTitle.TabIndex = 0;
        this.lblTitle.Text = "Alliance POS";
        // 
        // dgvSaleItems
        // 
        this.dgvSaleItems.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
        this.dgvSaleItems.BackgroundColor = System.Drawing.Color.White;
        this.dgvSaleItems.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        this.dgvSaleItems.Location = new System.Drawing.Point(20, 110);
        this.dgvSaleItems.Name = "dgvSaleItems";
        this.dgvSaleItems.RowHeadersVisible = false;
        this.dgvSaleItems.RowTemplate.Height = 28;
        this.dgvSaleItems.Size = new System.Drawing.Size(1360, 520);
        this.dgvSaleItems.TabIndex = 1;
        // 
        // panelBottom
        // 
        this.panelBottom.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
        this.panelBottom.Controls.Add(this.lblHelp);
        this.panelBottom.Controls.Add(this.lblTotalAmount);
        this.panelBottom.Controls.Add(this.lblTotal);
        this.panelBottom.Controls.Add(this.btnClear);
        this.panelBottom.Controls.Add(this.btnAddItem);
        this.panelBottom.Controls.Add(this.lstProductSuggestions);
        this.panelBottom.Controls.Add(this.txtCommand);
        this.panelBottom.Controls.Add(this.lblCommand);
        this.panelBottom.Controls.Add(this.panelFunctions);
        this.panelBottom.Location = new System.Drawing.Point(20, 645);
        this.panelBottom.Name = "panelBottom";
        this.panelBottom.Size = new System.Drawing.Size(1360, 270);
        this.panelBottom.TabIndex = 2;
        // 
        // lblHelp
        // 
        this.lblHelp.AutoSize = true;
        this.lblHelp.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblHelp.ForeColor = System.Drawing.Color.DimGray;
        this.lblHelp.Location = new System.Drawing.Point(18, 255);
        this.lblHelp.Name = "lblHelp";
        this.lblHelp.Size = new System.Drawing.Size(398, 15);
        this.lblHelp.TabIndex = 7;
        this.lblHelp.Text = "Enter product code or name. For quantity use format: 1.15 CHICKEN or CVN.";
        // 
        // lblTotalAmount
        // 
        this.lblTotalAmount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
        this.lblTotalAmount.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblTotalAmount.ForeColor = System.Drawing.Color.MidnightBlue;
        this.lblTotalAmount.Location = new System.Drawing.Point(1040, 108);
        this.lblTotalAmount.Name = "lblTotalAmount";
        this.lblTotalAmount.Size = new System.Drawing.Size(340, 70);
        this.lblTotalAmount.TabIndex = 6;
        this.lblTotalAmount.Text = "0.00";
        this.lblTotalAmount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        // 
        // lblTotal
        // 
        this.lblTotal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
        this.lblTotal.AutoSize = true;
        this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblTotal.Location = new System.Drawing.Point(1040, 80);
        this.lblTotal.Name = "lblTotal";
        this.lblTotal.Size = new System.Drawing.Size(96, 21);
        this.lblTotal.TabIndex = 5;
        this.lblTotal.Text = "Grand Total";
        // 
        // btnClear
        // 
        this.btnClear.BackColor = System.Drawing.Color.LightCoral;
        this.btnClear.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.btnClear.Location = new System.Drawing.Point(880, 40);
        this.btnClear.Name = "btnClear";
        this.btnClear.Size = new System.Drawing.Size(130, 40);
        this.btnClear.TabIndex = 4;
        this.btnClear.Text = "Clear Sale";
        this.btnClear.UseVisualStyleBackColor = false;
        this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
        // 
        // btnAddItem
        // 
        this.btnAddItem.BackColor = System.Drawing.Color.MediumSeaGreen;
        this.btnAddItem.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.btnAddItem.Location = new System.Drawing.Point(740, 40);
        this.btnAddItem.Name = "btnAddItem";
        this.btnAddItem.Size = new System.Drawing.Size(130, 40);
        this.btnAddItem.TabIndex = 3;
        this.btnAddItem.Text = "Add Item";
        this.btnAddItem.UseVisualStyleBackColor = false;
        this.btnAddItem.Click += new System.EventHandler(this.btnAddItem_Click);
        // 
        // txtCommand
        // 
        this.txtCommand.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
        this.txtCommand.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.txtCommand.Location = new System.Drawing.Point(18, 44);
        this.txtCommand.Name = "txtCommand";
        this.txtCommand.Size = new System.Drawing.Size(700, 32);
        this.txtCommand.TabIndex = 2;
        this.txtCommand.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtCommand_KeyDown);
        // 
        // lstProductSuggestions
        // 
        this.lstProductSuggestions.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
        this.lstProductSuggestions.FormattingEnabled = true;
        this.lstProductSuggestions.ItemHeight = 21;
        this.lstProductSuggestions.Location = new System.Drawing.Point(18, 85);
        this.lstProductSuggestions.Name = "lstProductSuggestions";
        this.lstProductSuggestions.Size = new System.Drawing.Size(700, 67);
        this.lstProductSuggestions.TabIndex = 8;
        this.lstProductSuggestions.Visible = false;
        // 
        // lblCommand
        // 
        this.lblCommand.AutoSize = true;
        this.lblCommand.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblCommand.Location = new System.Drawing.Point(18, 18);
        this.lblCommand.Name = "lblCommand";
        this.lblCommand.Size = new System.Drawing.Size(101, 20);
        this.lblCommand.TabIndex = 1;
        this.lblCommand.Text = "Command / PLU";
        // 
        // panelFunctions
        // 
        this.panelFunctions.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
        this.panelFunctions.Controls.Add(this.btnOption);
        this.panelFunctions.Controls.Add(this.btnPLU);
        this.panelFunctions.Controls.Add(this.btnManageProducts);
        this.panelFunctions.Controls.Add(this.btnPrice);
        this.panelFunctions.Controls.Add(this.btnUOM);
        this.panelFunctions.Controls.Add(this.btnDiscount);
        this.panelFunctions.Controls.Add(this.btnSummary);
        this.panelFunctions.Controls.Add(this.btnFranking);
        this.panelFunctions.Controls.Add(this.btnQuantity);
        this.panelFunctions.Controls.Add(this.btnOpenDrawer);
        this.panelFunctions.Controls.Add(this.btnRemoveItem);
        this.panelFunctions.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
        this.panelFunctions.Location = new System.Drawing.Point(18, 155);
        this.panelFunctions.Name = "panelFunctions";
        this.panelFunctions.Size = new System.Drawing.Size(880, 90);
        this.panelFunctions.TabIndex = 0;
        // 
        // btnOption
        // 
        this.btnOption.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.btnOption.Location = new System.Drawing.Point(3, 3);
        this.btnOption.Name = "btnOption";
        this.btnOption.Size = new System.Drawing.Size(95, 40);
        this.btnOption.TabIndex = 0;
        this.btnOption.Text = "F1 Option";
        this.btnOption.UseVisualStyleBackColor = true;
        // 
        // btnPLU
        // 
        this.btnPLU.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.btnPLU.Location = new System.Drawing.Point(104, 3);
        this.btnPLU.Name = "btnPLU";
        this.btnPLU.Size = new System.Drawing.Size(95, 40);
        this.btnPLU.TabIndex = 1;
        this.btnPLU.Text = "F2 PLU";
        this.btnPLU.UseVisualStyleBackColor = true;
        this.btnPLU.Click += new System.EventHandler(this.btnPLU_Click);
        // 
        // btnManageProducts
        // 
        this.btnManageProducts.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.btnManageProducts.Location = new System.Drawing.Point(205, 3);
        this.btnManageProducts.Name = "btnManageProducts";
        this.btnManageProducts.Size = new System.Drawing.Size(100, 40);
        this.btnManageProducts.TabIndex = 2;
        this.btnManageProducts.Text = "F6 Products";
        this.btnManageProducts.UseVisualStyleBackColor = true;
        this.btnManageProducts.Click += new System.EventHandler(this.btnManageProducts_Click);
        // 
        // btnPrice
        // 
        this.btnPrice.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.btnPrice.Location = new System.Drawing.Point(205, 3);
        this.btnPrice.Name = "btnPrice";
        this.btnPrice.Size = new System.Drawing.Size(95, 40);
        this.btnPrice.TabIndex = 2;
        this.btnPrice.Text = "F3 Price";
        this.btnPrice.UseVisualStyleBackColor = true;
        // 
        // btnUOM
        // 
        this.btnUOM.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.btnUOM.Location = new System.Drawing.Point(306, 3);
        this.btnUOM.Name = "btnUOM";
        this.btnUOM.Size = new System.Drawing.Size(95, 40);
        this.btnUOM.TabIndex = 3;
        this.btnUOM.Text = "F4 UOM";
        this.btnUOM.UseVisualStyleBackColor = true;
        // 
        // btnDiscount
        // 
        this.btnDiscount.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.btnDiscount.Location = new System.Drawing.Point(407, 3);
        this.btnDiscount.Name = "btnDiscount";
        this.btnDiscount.Size = new System.Drawing.Size(95, 40);
        this.btnDiscount.TabIndex = 4;
        this.btnDiscount.Text = "F5 Discount";
        this.btnDiscount.UseVisualStyleBackColor = true;
        // 
        // btnSummary
        // 
        this.btnSummary.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.btnSummary.Location = new System.Drawing.Point(508, 3);
        this.btnSummary.Name = "btnSummary";
        this.btnSummary.Size = new System.Drawing.Size(95, 40);
        this.btnSummary.TabIndex = 5;
        this.btnSummary.Text = "F7 Summary";
        this.btnSummary.UseVisualStyleBackColor = true;
        // 
        // btnFranking
        // 
        this.btnFranking.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.btnFranking.Location = new System.Drawing.Point(609, 3);
        this.btnFranking.Name = "btnFranking";
        this.btnFranking.Size = new System.Drawing.Size(95, 40);
        this.btnFranking.TabIndex = 6;
        this.btnFranking.Text = "F8 Franking";
        this.btnFranking.UseVisualStyleBackColor = true;
        // 
        // btnQuantity
        // 
        this.btnQuantity.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.btnQuantity.Location = new System.Drawing.Point(710, 3);
        this.btnQuantity.Name = "btnQuantity";
        this.btnQuantity.Size = new System.Drawing.Size(95, 40);
        this.btnQuantity.TabIndex = 7;
        this.btnQuantity.Text = "F9 Quantity";
        this.btnQuantity.UseVisualStyleBackColor = true;
        // 
        // btnOpenDrawer
        // 
        this.btnOpenDrawer.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.btnOpenDrawer.Location = new System.Drawing.Point(3, 49);
        this.btnOpenDrawer.Name = "btnOpenDrawer";
        this.btnOpenDrawer.Size = new System.Drawing.Size(95, 40);
        this.btnOpenDrawer.TabIndex = 8;
        this.btnOpenDrawer.Text = "Open Drawer";
        this.btnOpenDrawer.UseVisualStyleBackColor = true;
        // 
        // btnRemoveItem
        // 
        this.btnRemoveItem.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.btnRemoveItem.Location = new System.Drawing.Point(104, 49);
        this.btnRemoveItem.Name = "btnRemoveItem";
        this.btnRemoveItem.Size = new System.Drawing.Size(95, 40);
        this.btnRemoveItem.TabIndex = 9;
        this.btnRemoveItem.Text = "Remove Item";
        this.btnRemoveItem.UseVisualStyleBackColor = true;
        this.btnRemoveItem.Click += new System.EventHandler(this.btnRemoveItem_Click);
        // 
        // Form1
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 30F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(1400, 940);
        this.Controls.Add(this.panelBottom);
        this.Controls.Add(this.dgvSaleItems);
        this.Controls.Add(this.panelHeader);
        this.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.MinimumSize = new System.Drawing.Size(1420, 980);
        this.Name = "Form1";
        this.Text = "Alliance POS";
        this.panelHeader.ResumeLayout(false);
        this.panelHeader.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvSaleItems)).EndInit();
        this.panelBottom.ResumeLayout(false);
        this.panelBottom.PerformLayout();
        this.panelFunctions.ResumeLayout(false);
        this.ResumeLayout(false);
    }

    #endregion
}
