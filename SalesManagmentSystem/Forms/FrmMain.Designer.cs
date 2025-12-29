namespace SalesManagmentSystem
{
    partial class FrmMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmMain));
            btnProductManagment = new Button();
            panel1 = new Panel();
            btnSalesHistory = new Button();
            btnData = new Button();
            btnCategory = new Button();
            btnCustomers = new Button();
            btnSales = new Button();
            panel2 = new Panel();
            label1 = new Label();
            panel4 = new Panel();
            panel10 = new Panel();
            label6 = new Label();
            label4 = new Label();
            dgvTopProducts = new DataGridView();
            dgvRecentSales = new DataGridView();
            panel9 = new Panel();
            lblTodaySalesCount = new Label();
            label9 = new Label();
            panel8 = new Panel();
            lblTodayTurnover = new Label();
            label7 = new Label();
            panel7 = new Panel();
            lblTotalCustomer = new Label();
            label5 = new Label();
            panel6 = new Panel();
            lblTotalProduct = new Label();
            label3 = new Label();
            tableLayoutPanel1 = new TableLayoutPanel();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel4.SuspendLayout();
            panel10.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTopProducts).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvRecentSales).BeginInit();
            panel9.SuspendLayout();
            panel8.SuspendLayout();
            panel7.SuspendLayout();
            panel6.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // btnProductManagment
            // 
            btnProductManagment.Dock = DockStyle.Top;
            btnProductManagment.FlatAppearance.BorderSize = 0;
            btnProductManagment.FlatStyle = FlatStyle.Flat;
            btnProductManagment.Font = new Font("Segoe UI", 12F);
            btnProductManagment.ForeColor = Color.Snow;
            btnProductManagment.Image = (Image)resources.GetObject("btnProductManagment.Image");
            btnProductManagment.ImageAlign = ContentAlignment.MiddleRight;
            btnProductManagment.Location = new Point(0, 317);
            btnProductManagment.Name = "btnProductManagment";
            btnProductManagment.Padding = new Padding(10, 0, 32, 0);
            btnProductManagment.Size = new Size(400, 117);
            btnProductManagment.TabIndex = 0;
            btnProductManagment.Text = "Ürün Yönetimi";
            btnProductManagment.TextAlign = ContentAlignment.MiddleLeft;
            btnProductManagment.UseVisualStyleBackColor = true;
            btnProductManagment.Click += btnProductManagment_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(51, 51, 76);
            panel1.Controls.Add(btnSalesHistory);
            panel1.Controls.Add(btnData);
            panel1.Controls.Add(btnCategory);
            panel1.Controls.Add(btnCustomers);
            panel1.Controls.Add(btnProductManagment);
            panel1.Controls.Add(btnSales);
            panel1.Controls.Add(panel2);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(400, 1023);
            panel1.TabIndex = 3;
            // 
            // btnSalesHistory
            // 
            btnSalesHistory.Dock = DockStyle.Top;
            btnSalesHistory.FlatAppearance.BorderSize = 0;
            btnSalesHistory.FlatStyle = FlatStyle.Flat;
            btnSalesHistory.Font = new Font("Segoe UI", 12F);
            btnSalesHistory.ForeColor = Color.Snow;
            btnSalesHistory.Image = (Image)resources.GetObject("btnSalesHistory.Image");
            btnSalesHistory.ImageAlign = ContentAlignment.MiddleRight;
            btnSalesHistory.Location = new Point(0, 785);
            btnSalesHistory.Name = "btnSalesHistory";
            btnSalesHistory.Padding = new Padding(10, 0, 32, 0);
            btnSalesHistory.Size = new Size(400, 117);
            btnSalesHistory.TabIndex = 4;
            btnSalesHistory.Text = "Satış Geçmişi";
            btnSalesHistory.TextAlign = ContentAlignment.MiddleLeft;
            btnSalesHistory.UseVisualStyleBackColor = true;
            btnSalesHistory.Click += btnSalesHistory_Click;
            // 
            // btnData
            // 
            btnData.Dock = DockStyle.Top;
            btnData.FlatAppearance.BorderSize = 0;
            btnData.FlatStyle = FlatStyle.Flat;
            btnData.Font = new Font("Segoe UI", 12F);
            btnData.ForeColor = Color.Snow;
            btnData.Image = (Image)resources.GetObject("btnData.Image");
            btnData.ImageAlign = ContentAlignment.MiddleRight;
            btnData.Location = new Point(0, 668);
            btnData.Name = "btnData";
            btnData.Padding = new Padding(10, 0, 32, 0);
            btnData.Size = new Size(400, 117);
            btnData.TabIndex = 7;
            btnData.Text = "Veriler";
            btnData.TextAlign = ContentAlignment.MiddleLeft;
            btnData.UseVisualStyleBackColor = true;
            btnData.Click += btnData_Click;
            // 
            // btnCategory
            // 
            btnCategory.Dock = DockStyle.Top;
            btnCategory.FlatAppearance.BorderSize = 0;
            btnCategory.FlatStyle = FlatStyle.Flat;
            btnCategory.Font = new Font("Segoe UI", 12F);
            btnCategory.ForeColor = Color.Snow;
            btnCategory.Image = (Image)resources.GetObject("btnCategory.Image");
            btnCategory.ImageAlign = ContentAlignment.MiddleRight;
            btnCategory.Location = new Point(0, 551);
            btnCategory.Name = "btnCategory";
            btnCategory.Padding = new Padding(10, 0, 32, 0);
            btnCategory.Size = new Size(400, 117);
            btnCategory.TabIndex = 6;
            btnCategory.Text = "Kategoriler";
            btnCategory.TextAlign = ContentAlignment.MiddleLeft;
            btnCategory.UseVisualStyleBackColor = true;
            btnCategory.Click += btnCategory_Click;
            // 
            // btnCustomers
            // 
            btnCustomers.Dock = DockStyle.Top;
            btnCustomers.FlatAppearance.BorderSize = 0;
            btnCustomers.FlatStyle = FlatStyle.Flat;
            btnCustomers.Font = new Font("Segoe UI", 12F);
            btnCustomers.ForeColor = Color.Snow;
            btnCustomers.Image = (Image)resources.GetObject("btnCustomers.Image");
            btnCustomers.ImageAlign = ContentAlignment.MiddleRight;
            btnCustomers.Location = new Point(0, 434);
            btnCustomers.Name = "btnCustomers";
            btnCustomers.Padding = new Padding(10, 0, 32, 0);
            btnCustomers.Size = new Size(400, 117);
            btnCustomers.TabIndex = 5;
            btnCustomers.Text = "Müşteriler";
            btnCustomers.TextAlign = ContentAlignment.MiddleLeft;
            btnCustomers.UseVisualStyleBackColor = true;
            btnCustomers.Click += btnCustomers_Click;
            // 
            // btnSales
            // 
            btnSales.Dock = DockStyle.Top;
            btnSales.FlatAppearance.BorderSize = 0;
            btnSales.FlatStyle = FlatStyle.Flat;
            btnSales.Font = new Font("Segoe UI", 12F);
            btnSales.ForeColor = Color.Snow;
            btnSales.Image = (Image)resources.GetObject("btnSales.Image");
            btnSales.ImageAlign = ContentAlignment.MiddleRight;
            btnSales.Location = new Point(0, 200);
            btnSales.Name = "btnSales";
            btnSales.Padding = new Padding(10, 0, 32, 0);
            btnSales.Size = new Size(400, 117);
            btnSales.TabIndex = 3;
            btnSales.Text = "Satış Yap";
            btnSales.TextAlign = ContentAlignment.MiddleLeft;
            btnSales.UseVisualStyleBackColor = true;
            btnSales.Click += btnSales_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(39, 39, 58);
            panel2.Controls.Add(label1);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(400, 200);
            panel2.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tahoma", 16.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ControlLightLight;
            label1.Location = new Point(12, 65);
            label1.Name = "label1";
            label1.Size = new Size(377, 52);
            label1.TabIndex = 0;
            label1.Text = "Satış Takip Sistemi";
            // 
            // panel4
            // 
            panel4.BackColor = SystemColors.ButtonFace;
            panel4.Controls.Add(panel10);
            panel4.Dock = DockStyle.Bottom;
            panel4.Location = new Point(400, 209);
            panel4.Name = "panel4";
            panel4.Size = new Size(1610, 814);
            panel4.TabIndex = 5;
            panel4.Paint += panel4_Paint;
            // 
            // panel10
            // 
            panel10.Controls.Add(label6);
            panel10.Controls.Add(label4);
            panel10.Controls.Add(dgvTopProducts);
            panel10.Controls.Add(dgvRecentSales);
            panel10.Dock = DockStyle.Fill;
            panel10.Location = new Point(0, 0);
            panel10.Name = "panel10";
            panel10.Padding = new Padding(0, 60, 0, 0);
            panel10.Size = new Size(1610, 814);
            panel10.TabIndex = 1;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(1086, 25);
            label6.Name = "label6";
            label6.Size = new Size(265, 32);
            label6.TabIndex = 3;
            label6.Text = "EN ÇOK SATAN 5 ÜRÜN";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(260, 25);
            label4.Name = "label4";
            label4.Size = new Size(266, 32);
            label4.TabIndex = 2;
            label4.Text = "SON YAPILAN SATIŞLAR";
            // 
            // dgvTopProducts
            // 
            dgvTopProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTopProducts.Dock = DockStyle.Right;
            dgvTopProducts.Location = new Point(785, 60);
            dgvTopProducts.Name = "dgvTopProducts";
            dgvTopProducts.RowHeadersWidth = 82;
            dgvTopProducts.Size = new Size(825, 754);
            dgvTopProducts.TabIndex = 1;
            // 
            // dgvRecentSales
            // 
            dgvRecentSales.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRecentSales.Dock = DockStyle.Left;
            dgvRecentSales.Location = new Point(0, 60);
            dgvRecentSales.Name = "dgvRecentSales";
            dgvRecentSales.RowHeadersWidth = 82;
            dgvRecentSales.Size = new Size(774, 754);
            dgvRecentSales.TabIndex = 0;
            // 
            // panel9
            // 
            panel9.BackColor = Color.DarkMagenta;
            panel9.Controls.Add(lblTodaySalesCount);
            panel9.Controls.Add(label9);
            panel9.Location = new Point(405, 3);
            panel9.Name = "panel9";
            panel9.Size = new Size(396, 194);
            panel9.TabIndex = 3;
            // 
            // lblTodaySalesCount
            // 
            lblTodaySalesCount.AutoSize = true;
            lblTodaySalesCount.Font = new Font("Segoe UI", 12F);
            lblTodaySalesCount.ForeColor = Color.Snow;
            lblTodaySalesCount.Location = new Point(188, 117);
            lblTodaySalesCount.Name = "lblTodaySalesCount";
            lblTodaySalesCount.Size = new Size(37, 45);
            lblTodaySalesCount.TabIndex = 1;
            lblTodaySalesCount.Text = "0";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 12F);
            label9.ForeColor = Color.Snow;
            label9.Location = new Point(119, 58);
            label9.Name = "label9";
            label9.Size = new Size(179, 45);
            label9.TabIndex = 0;
            label9.Text = "Satış Adedi";
            // 
            // panel8
            // 
            panel8.BackColor = Color.OliveDrab;
            panel8.Controls.Add(lblTodayTurnover);
            panel8.Controls.Add(label7);
            panel8.Location = new Point(807, 3);
            panel8.Name = "panel8";
            panel8.Size = new Size(396, 194);
            panel8.TabIndex = 2;
            // 
            // lblTodayTurnover
            // 
            lblTodayTurnover.Dock = DockStyle.Bottom;
            lblTodayTurnover.Font = new Font("Segoe UI", 12F);
            lblTodayTurnover.ForeColor = Color.Snow;
            lblTodayTurnover.Location = new Point(0, 117);
            lblTodayTurnover.Name = "lblTodayTurnover";
            lblTodayTurnover.Size = new Size(396, 77);
            lblTodayTurnover.TabIndex = 1;
            lblTodayTurnover.Text = "0";
            lblTodayTurnover.TextAlign = ContentAlignment.TopCenter;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 12F);
            label7.ForeColor = Color.Snow;
            label7.Location = new Point(165, 58);
            label7.Name = "label7";
            label7.Size = new Size(78, 45);
            label7.TabIndex = 0;
            label7.Text = "Ciro";
            // 
            // panel7
            // 
            panel7.BackColor = Color.IndianRed;
            panel7.Controls.Add(lblTotalCustomer);
            panel7.Controls.Add(label5);
            panel7.Location = new Point(3, 3);
            panel7.Name = "panel7";
            panel7.Size = new Size(396, 194);
            panel7.TabIndex = 1;
            // 
            // lblTotalCustomer
            // 
            lblTotalCustomer.AutoSize = true;
            lblTotalCustomer.Font = new Font("Segoe UI", 12F);
            lblTotalCustomer.ForeColor = Color.Snow;
            lblTotalCustomer.Location = new Point(190, 117);
            lblTotalCustomer.Name = "lblTotalCustomer";
            lblTotalCustomer.Size = new Size(37, 45);
            lblTotalCustomer.TabIndex = 1;
            lblTotalCustomer.Text = "0";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F);
            label5.ForeColor = Color.Snow;
            label5.Location = new Point(112, 58);
            label5.Name = "label5";
            label5.Size = new Size(215, 45);
            label5.TabIndex = 0;
            label5.Text = "Müşteri Sayısı";
            // 
            // panel6
            // 
            panel6.BackColor = Color.DarkSlateBlue;
            panel6.Controls.Add(lblTotalProduct);
            panel6.Controls.Add(label3);
            panel6.Location = new Point(1209, 3);
            panel6.Name = "panel6";
            panel6.Size = new Size(398, 194);
            panel6.TabIndex = 0;
            // 
            // lblTotalProduct
            // 
            lblTotalProduct.AutoSize = true;
            lblTotalProduct.Font = new Font("Segoe UI", 12F);
            lblTotalProduct.ForeColor = Color.Snow;
            lblTotalProduct.Location = new Point(180, 117);
            lblTotalProduct.Name = "lblTotalProduct";
            lblTotalProduct.Size = new Size(37, 45);
            lblTotalProduct.TabIndex = 1;
            lblTotalProduct.Text = "0";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F);
            label3.ForeColor = Color.Snow;
            label3.Location = new Point(110, 58);
            label3.Name = "label3";
            label3.Size = new Size(176, 45);
            label3.TabIndex = 0;
            label3.Text = "Ürün Sayısı";
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 4;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.Controls.Add(panel6, 3, 0);
            tableLayoutPanel1.Controls.Add(panel8, 2, 0);
            tableLayoutPanel1.Controls.Add(panel9, 1, 0);
            tableLayoutPanel1.Controls.Add(panel7, 0, 0);
            tableLayoutPanel1.Dock = DockStyle.Top;
            tableLayoutPanel1.Location = new Point(400, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(1610, 200);
            tableLayoutPanel1.TabIndex = 6;
            // 
            // FrmMain
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(2010, 1023);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(panel4);
            Controls.Add(panel1);
            MaximizeBox = false;
            MaximumSize = new Size(2036, 1094);
            MinimumSize = new Size(2036, 1094);
            Name = "FrmMain";
            ShowIcon = false;
            Text = "Satış Takip Sistemi";
            Load += FrmMain_Load;
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel4.ResumeLayout(false);
            panel10.ResumeLayout(false);
            panel10.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTopProducts).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvRecentSales).EndInit();
            panel9.ResumeLayout(false);
            panel9.PerformLayout();
            panel8.ResumeLayout(false);
            panel8.PerformLayout();
            panel7.ResumeLayout(false);
            panel7.PerformLayout();
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            tableLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Button btnProductManagment;
        private Panel panel1;
        private Panel panel2;
        private Label label1;
        private Panel panel4;
        private Button btnSalesHistory;
        private Button btnSales;
        private Button btnCustomers;
        private Panel panel9;
        private Panel panel8;
        private Panel panel7;
        private Panel panel6;
        private Label lblTodaySalesCount;
        private Label label9;
        private Label lblTodayTurnover;
        private Label label7;
        private Label lblTotalCustomer;
        private Label label5;
        private Label lblTotalProduct;
        private Label label3;
        private Panel panel10;
        private DataGridView dgvTopProducts;
        private DataGridView dgvRecentSales;
        private Label label6;
        private Label label4;
        private Button btnCategory;
        private TableLayoutPanel tableLayoutPanel1;
        private Button btnData;
    }
}
