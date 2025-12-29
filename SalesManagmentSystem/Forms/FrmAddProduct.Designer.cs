namespace SalesManagmentSystem.Forms
{
    partial class FrmAddProduct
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmAddProduct));
            lblBarcodeNo = new Label();
            txtBarcodeNo = new TextBox();
            txtProductName = new TextBox();
            numStock = new NumericUpDown();
            dgvProducts = new DataGridView();
            tableLayoutPanel1 = new TableLayoutPanel();
            btnUpdate = new Button();
            btnAdd = new Button();
            btnDelete = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            panel1 = new Panel();
            cmbCategory = new ComboBox();
            txtPrice = new MaskedTextBox();
            ((System.ComponentModel.ISupportInitialize)numStock).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            tableLayoutPanel1.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // lblBarcodeNo
            // 
            lblBarcodeNo.AutoSize = true;
            lblBarcodeNo.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBarcodeNo.ForeColor = Color.Snow;
            lblBarcodeNo.Location = new Point(175, 196);
            lblBarcodeNo.Name = "lblBarcodeNo";
            lblBarcodeNo.Size = new Size(184, 38);
            lblBarcodeNo.TabIndex = 0;
            lblBarcodeNo.Text = "Barkod No";
            // 
            // txtBarcodeNo
            // 
            txtBarcodeNo.Location = new Point(397, 199);
            txtBarcodeNo.Name = "txtBarcodeNo";
            txtBarcodeNo.Size = new Size(240, 39);
            txtBarcodeNo.TabIndex = 5;
            // 
            // txtProductName
            // 
            txtProductName.Location = new Point(397, 254);
            txtProductName.Name = "txtProductName";
            txtProductName.Size = new Size(240, 39);
            txtProductName.TabIndex = 6;
            // 
            // numStock
            // 
            numStock.Location = new Point(397, 419);
            numStock.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numStock.Name = "numStock";
            numStock.Size = new Size(240, 39);
            numStock.TabIndex = 9;
            // 
            // dgvProducts
            // 
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProducts.Dock = DockStyle.Fill;
            dgvProducts.Location = new Point(0, 0);
            dgvProducts.Name = "dgvProducts";
            dgvProducts.ReadOnly = true;
            dgvProducts.RowHeadersWidth = 82;
            dgvProducts.Size = new Size(709, 929);
            dgvProducts.TabIndex = 13;
            dgvProducts.CellClick += dgvProducts_CellClick;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 3;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel1.Controls.Add(btnUpdate, 2, 0);
            tableLayoutPanel1.Controls.Add(btnAdd, 0, 0);
            tableLayoutPanel1.Controls.Add(btnDelete, 1, 0);
            tableLayoutPanel1.Dock = DockStyle.Bottom;
            tableLayoutPanel1.Location = new Point(0, 929);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.Size = new Size(1574, 200);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // btnUpdate
            // 
            btnUpdate.Dock = DockStyle.Fill;
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Font = new Font("Segoe UI", 12F);
            btnUpdate.ForeColor = Color.Snow;
            btnUpdate.Image = (Image)resources.GetObject("btnUpdate.Image");
            btnUpdate.ImageAlign = ContentAlignment.MiddleRight;
            btnUpdate.Location = new Point(1051, 3);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Padding = new Padding(10, 0, 32, 0);
            btnUpdate.Size = new Size(520, 194);
            btnUpdate.TabIndex = 15;
            btnUpdate.Text = "Güncelle";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnAdd
            // 
            btnAdd.Dock = DockStyle.Fill;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 12F);
            btnAdd.ForeColor = Color.Snow;
            btnAdd.Image = (Image)resources.GetObject("btnAdd.Image");
            btnAdd.ImageAlign = ContentAlignment.MiddleRight;
            btnAdd.Location = new Point(3, 3);
            btnAdd.Name = "btnAdd";
            btnAdd.Padding = new Padding(10, 0, 32, 0);
            btnAdd.Size = new Size(518, 194);
            btnAdd.TabIndex = 14;
            btnAdd.Text = "Ekle";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnDelete
            // 
            btnDelete.Dock = DockStyle.Fill;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 12F);
            btnDelete.ForeColor = Color.Snow;
            btnDelete.Image = (Image)resources.GetObject("btnDelete.Image");
            btnDelete.ImageAlign = ContentAlignment.MiddleRight;
            btnDelete.Location = new Point(527, 3);
            btnDelete.Name = "btnDelete";
            btnDelete.Padding = new Padding(10, 0, 32, 0);
            btnDelete.Size = new Size(518, 194);
            btnDelete.TabIndex = 13;
            btnDelete.Text = "Sil";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Snow;
            label1.Location = new Point(203, 255);
            label1.Name = "label1";
            label1.Size = new Size(156, 38);
            label1.TabIndex = 14;
            label1.Text = "Ürün Adı";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Snow;
            label2.Location = new Point(208, 310);
            label2.Name = "label2";
            label2.Size = new Size(151, 38);
            label2.TabIndex = 15;
            label2.Text = "Kategori";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Snow;
            label3.Location = new Point(265, 364);
            label3.Name = "label3";
            label3.Size = new Size(94, 38);
            label3.TabIndex = 16;
            label3.Text = "Fiyat";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.Snow;
            label4.Location = new Point(269, 420);
            label4.Name = "label4";
            label4.Size = new Size(90, 38);
            label4.TabIndex = 17;
            label4.Text = "Stok";
            // 
            // panel1
            // 
            panel1.Controls.Add(dgvProducts);
            panel1.Dock = DockStyle.Right;
            panel1.Location = new Point(865, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(709, 929);
            panel1.TabIndex = 18;
            // 
            // cmbCategory
            // 
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new Point(397, 308);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(242, 40);
            cmbCategory.TabIndex = 19;
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(397, 363);
            txtPrice.Mask = "00000";
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(240, 39);
            txtPrice.TabIndex = 20;
            txtPrice.ValidatingType = typeof(int);
            // 
            // FrmAddProduct
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(51, 51, 76);
            ClientSize = new Size(1574, 1129);
            Controls.Add(txtPrice);
            Controls.Add(cmbCategory);
            Controls.Add(panel1);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(numStock);
            Controls.Add(txtProductName);
            Controls.Add(txtBarcodeNo);
            Controls.Add(lblBarcodeNo);
            MaximizeBox = false;
            MaximumSize = new Size(1600, 1200);
            MinimumSize = new Size(1600, 1200);
            Name = "FrmAddProduct";
            Text = "Ürün Yönetimi";
            Load += FrmAddProduct_Load;
            ((System.ComponentModel.ISupportInitialize)numStock).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            tableLayoutPanel1.ResumeLayout(false);
            panel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBarcodeNo;
        private TextBox txtBarcodeNo;
        private TextBox txtProductName;
        private NumericUpDown numStock;
        private DataGridView dgvProducts;
        private TableLayoutPanel tableLayoutPanel1;
        private Button btnDelete;
        private Button btnUpdate;
        private Button btnAdd;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Panel panel1;
        private ComboBox cmbCategory;
        private MaskedTextBox txtPrice;
    }
}