namespace SalesManagmentSystem.Forms
{
    partial class FrmCategories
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmCategories));
            panel1 = new Panel();
            dgvCategories = new DataGridView();
            tableLayoutPanel1 = new TableLayoutPanel();
            btnUpdate = new Button();
            btnAdd = new Button();
            btnDelete = new Button();
            txtCategoryName = new TextBox();
            lblBarcodeNo = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCategories).BeginInit();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(dgvCategories);
            panel1.Dock = DockStyle.Right;
            panel1.Location = new Point(865, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(709, 929);
            panel1.TabIndex = 30;
            // 
            // dgvCategories
            // 
            dgvCategories.AllowUserToAddRows = false;
            dgvCategories.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCategories.Dock = DockStyle.Fill;
            dgvCategories.Location = new Point(0, 0);
            dgvCategories.Name = "dgvCategories";
            dgvCategories.ReadOnly = true;
            dgvCategories.RowHeadersWidth = 82;
            dgvCategories.Size = new Size(709, 929);
            dgvCategories.TabIndex = 13;
            dgvCategories.CellClick += dgvCategories_CellClick;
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
            tableLayoutPanel1.TabIndex = 21;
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
            // txtCategoryName
            // 
            txtCategoryName.Location = new Point(365, 318);
            txtCategoryName.Name = "txtCategoryName";
            txtCategoryName.Size = new Size(240, 39);
            txtCategoryName.TabIndex = 23;
            // 
            // lblBarcodeNo
            // 
            lblBarcodeNo.AutoSize = true;
            lblBarcodeNo.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBarcodeNo.ForeColor = Color.Snow;
            lblBarcodeNo.Location = new Point(143, 315);
            lblBarcodeNo.Name = "lblBarcodeNo";
            lblBarcodeNo.Size = new Size(213, 38);
            lblBarcodeNo.TabIndex = 22;
            lblBarcodeNo.Text = "Kategori Adı";
            // 
            // FrmCategories
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(51, 51, 76);
            ClientSize = new Size(1574, 1129);
            Controls.Add(panel1);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(txtCategoryName);
            Controls.Add(lblBarcodeNo);
            MaximizeBox = false;
            MaximumSize = new Size(1600, 1200);
            MinimumSize = new Size(1600, 1200);
            Name = "FrmCategories";
            ShowIcon = false;
            Text = "Kategori";
            Load += FrmCategories_Load;
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCategories).EndInit();
            tableLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MaskedTextBox mTxtPrice;
        private ComboBox cmbCategory;
        private Panel panel1;
        private DataGridView dgvCategories;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private TableLayoutPanel tableLayoutPanel1;
        private Button btnUpdate;
        private Button btnAdd;
        private Button btnDelete;
        private NumericUpDown numStock;
        private TextBox txtProductName;
        private TextBox txtCategoryName;
        private Label lblBarcodeNo;
    }
}