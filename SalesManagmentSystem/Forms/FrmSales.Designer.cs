namespace SalesManagmentSystem.Forms
{
    partial class FrmSales
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmSales));
            panel2 = new Panel();
            tableLayoutPanel1 = new TableLayoutPanel();
            btnClear = new Button();
            btnSale = new Button();
            lblTotalAmount = new Label();
            label1 = new Label();
            dgvBasket = new DataGridView();
            ProductId = new DataGridViewTextBoxColumn();
            ProductName = new DataGridViewTextBoxColumn();
            Quantity = new DataGridViewTextBoxColumn();
            Price = new DataGridViewTextBoxColumn();
            TotalAmount = new DataGridViewTextBoxColumn();
            flpProducts = new FlowLayoutPanel();
            cmbCustomers = new ComboBox();
            tableLayoutPanel2 = new TableLayoutPanel();
            label3 = new Label();
            cmbCategory = new ComboBox();
            label2 = new Label();
            panel1 = new Panel();
            panel2.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBasket).BeginInit();
            tableLayoutPanel2.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(51, 51, 76);
            panel2.Controls.Add(tableLayoutPanel1);
            panel2.Controls.Add(lblTotalAmount);
            panel2.Controls.Add(label1);
            panel2.Dock = DockStyle.Bottom;
            panel2.Location = new Point(0, 750);
            panel2.Name = "panel2";
            panel2.Size = new Size(1550, 150);
            panel2.TabIndex = 1;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(btnClear, 1, 0);
            tableLayoutPanel1.Controls.Add(btnSale, 0, 0);
            tableLayoutPanel1.Dock = DockStyle.Right;
            tableLayoutPanel1.Location = new Point(665, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(885, 150);
            tableLayoutPanel1.TabIndex = 4;
            // 
            // btnClear
            // 
            btnClear.Dock = DockStyle.Fill;
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI", 12F);
            btnClear.ForeColor = Color.Snow;
            btnClear.Image = (Image)resources.GetObject("btnClear.Image");
            btnClear.ImageAlign = ContentAlignment.MiddleRight;
            btnClear.Location = new Point(445, 3);
            btnClear.Name = "btnClear";
            btnClear.Padding = new Padding(10, 0, 32, 0);
            btnClear.Size = new Size(437, 144);
            btnClear.TabIndex = 16;
            btnClear.Text = "Temizle";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnSale
            // 
            btnSale.Dock = DockStyle.Fill;
            btnSale.FlatAppearance.BorderSize = 0;
            btnSale.FlatStyle = FlatStyle.Flat;
            btnSale.Font = new Font("Segoe UI", 12F);
            btnSale.ForeColor = Color.Snow;
            btnSale.Image = (Image)resources.GetObject("btnSale.Image");
            btnSale.ImageAlign = ContentAlignment.MiddleRight;
            btnSale.Location = new Point(3, 3);
            btnSale.Name = "btnSale";
            btnSale.Padding = new Padding(10, 0, 32, 0);
            btnSale.Size = new Size(436, 144);
            btnSale.TabIndex = 15;
            btnSale.Text = "Satış";
            btnSale.UseVisualStyleBackColor = true;
            btnSale.Click += btnSale_Click;
            // 
            // lblTotalAmount
            // 
            lblTotalAmount.AutoSize = true;
            lblTotalAmount.Dock = DockStyle.Left;
            lblTotalAmount.Font = new Font("Segoe UI", 12F);
            lblTotalAmount.ForeColor = Color.Snow;
            lblTotalAmount.Location = new Point(246, 0);
            lblTotalAmount.Name = "lblTotalAmount";
            lblTotalAmount.Size = new Size(104, 45);
            lblTotalAmount.TabIndex = 1;
            lblTotalAmount.Text = "0.00 ₺";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Dock = DockStyle.Left;
            label1.Font = new Font("Segoe UI", 12F);
            label1.ForeColor = Color.Snow;
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(246, 45);
            label1.TabIndex = 0;
            label1.Text = "GENEL TOPLAM";
            // 
            // dgvBasket
            // 
            dgvBasket.AllowUserToAddRows = false;
            dgvBasket.AllowUserToDeleteRows = false;
            dgvBasket.AllowUserToResizeColumns = false;
            dgvBasket.AllowUserToResizeRows = false;
            dgvBasket.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBasket.Columns.AddRange(new DataGridViewColumn[] { ProductId, ProductName, Quantity, Price, TotalAmount });
            dgvBasket.Dock = DockStyle.Right;
            dgvBasket.Location = new Point(665, 0);
            dgvBasket.Name = "dgvBasket";
            dgvBasket.ReadOnly = true;
            dgvBasket.RowHeadersWidth = 82;
            dgvBasket.Size = new Size(885, 750);
            dgvBasket.TabIndex = 2;
            dgvBasket.CellDoubleClick += dgvBasket_CellDoubleClick;
            // 
            // ProductId
            // 
            ProductId.HeaderText = "Column1";
            ProductId.MinimumWidth = 10;
            ProductId.Name = "ProductId";
            ProductId.ReadOnly = true;
            ProductId.Visible = false;
            ProductId.Width = 200;
            // 
            // ProductName
            // 
            ProductName.HeaderText = "Ürün";
            ProductName.MinimumWidth = 10;
            ProductName.Name = "ProductName";
            ProductName.ReadOnly = true;
            ProductName.Width = 200;
            // 
            // Quantity
            // 
            Quantity.HeaderText = "Adet";
            Quantity.MinimumWidth = 10;
            Quantity.Name = "Quantity";
            Quantity.ReadOnly = true;
            Quantity.Width = 200;
            // 
            // Price
            // 
            Price.HeaderText = "Fiyat";
            Price.MinimumWidth = 10;
            Price.Name = "Price";
            Price.ReadOnly = true;
            Price.Width = 200;
            // 
            // TotalAmount
            // 
            TotalAmount.HeaderText = "Toplam Fiyat";
            TotalAmount.MinimumWidth = 10;
            TotalAmount.Name = "TotalAmount";
            TotalAmount.ReadOnly = true;
            TotalAmount.Width = 200;
            // 
            // flpProducts
            // 
            flpProducts.AutoScroll = true;
            flpProducts.Dock = DockStyle.Fill;
            flpProducts.Location = new Point(0, 0);
            flpProducts.Name = "flpProducts";
            flpProducts.Size = new Size(665, 750);
            flpProducts.TabIndex = 3;
            // 
            // cmbCustomers
            // 
            cmbCustomers.Dock = DockStyle.Fill;
            cmbCustomers.FormattingEnabled = true;
            cmbCustomers.Location = new Point(3, 49);
            cmbCustomers.Name = "cmbCustomers";
            cmbCustomers.Size = new Size(326, 40);
            cmbCustomers.TabIndex = 0;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 2;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.Controls.Add(label3, 1, 0);
            tableLayoutPanel2.Controls.Add(cmbCustomers, 0, 1);
            tableLayoutPanel2.Controls.Add(cmbCategory, 1, 1);
            tableLayoutPanel2.Controls.Add(label2, 0, 0);
            tableLayoutPanel2.Dock = DockStyle.Bottom;
            tableLayoutPanel2.Location = new Point(0, 3);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 2;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.Size = new Size(665, 93);
            tableLayoutPanel2.TabIndex = 0;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Dock = DockStyle.Fill;
            label3.Location = new Point(335, 0);
            label3.Name = "label3";
            label3.Size = new Size(327, 46);
            label3.TabIndex = 3;
            label3.Text = "Kategori";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // cmbCategory
            // 
            cmbCategory.Dock = DockStyle.Fill;
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new Point(335, 49);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(327, 40);
            cmbCategory.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Dock = DockStyle.Fill;
            label2.Location = new Point(3, 0);
            label2.Name = "label2";
            label2.Size = new Size(326, 46);
            label2.TabIndex = 2;
            label2.Text = "Müşteri";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panel1
            // 
            panel1.Controls.Add(tableLayoutPanel2);
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point(0, 654);
            panel1.Name = "panel1";
            panel1.Size = new Size(665, 96);
            panel1.TabIndex = 4;
            // 
            // FrmSales
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1550, 900);
            Controls.Add(panel1);
            Controls.Add(flpProducts);
            Controls.Add(dgvBasket);
            Controls.Add(panel2);
            MinimumSize = new Size(1576, 971);
            Name = "FrmSales";
            ShowIcon = false;
            Text = "Satış Yap";
            WindowState = FormWindowState.Maximized;
            Load += FrmSales_Load;
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            tableLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvBasket).EndInit();
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel2.PerformLayout();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private Panel panel2;
        private Label lblTotalAmount;
        private Label label1;
        private TableLayoutPanel tableLayoutPanel1;
        private Button btnSale;
        private DataGridView dgvBasket;
        private FlowLayoutPanel flpProducts;
        private DataGridViewTextBoxColumn ProductId;
        private DataGridViewTextBoxColumn ProductName;
        private DataGridViewTextBoxColumn Quantity;
        private DataGridViewTextBoxColumn Price;
        private DataGridViewTextBoxColumn TotalAmount;
        private Button btnClear;
        private ComboBox cmbCustomers;
        private TableLayoutPanel tableLayoutPanel2;
        private Label label3;
        private ComboBox cmbCategory;
        private Label label2;
        private Panel panel1;
    }
}