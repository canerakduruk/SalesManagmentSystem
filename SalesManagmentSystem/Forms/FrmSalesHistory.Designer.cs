namespace SalesManagmentSystem.Forms
{
    partial class FrmSalesHistory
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmSalesHistory));
            panel1 = new Panel();
            label2 = new Label();
            label1 = new Label();
            btnList = new Button();
            dateTimePicker2 = new DateTimePicker();
            dateTimePicker1 = new DateTimePicker();
            dgvHistory = new DataGridView();
            panel2 = new Panel();
            lblTotalAmount = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHistory).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(51, 51, 76);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(btnList);
            panel1.Controls.Add(dateTimePicker2);
            panel1.Controls.Add(dateTimePicker1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1574, 200);
            panel1.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.ForeColor = Color.Snow;
            label2.Location = new Point(128, 107);
            label2.Name = "label2";
            label2.Size = new Size(79, 45);
            label2.TabIndex = 18;
            label2.Text = "Bitiş";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F);
            label1.ForeColor = Color.Snow;
            label1.Location = new Point(55, 45);
            label1.Name = "label1";
            label1.Size = new Size(152, 45);
            label1.TabIndex = 17;
            label1.Text = "Başlangıç";
            // 
            // btnList
            // 
            btnList.Dock = DockStyle.Right;
            btnList.FlatAppearance.BorderSize = 0;
            btnList.FlatStyle = FlatStyle.Flat;
            btnList.Font = new Font("Segoe UI", 12F);
            btnList.ForeColor = Color.Snow;
            btnList.Image = (Image)resources.GetObject("btnList.Image");
            btnList.ImageAlign = ContentAlignment.MiddleRight;
            btnList.Location = new Point(1210, 0);
            btnList.Name = "btnList";
            btnList.Padding = new Padding(10, 0, 32, 0);
            btnList.Size = new Size(364, 200);
            btnList.TabIndex = 16;
            btnList.Text = "Listele";
            btnList.UseVisualStyleBackColor = true;
            btnList.Click += btnList_Click;
            // 
            // dateTimePicker2
            // 
            dateTimePicker2.Location = new Point(229, 113);
            dateTimePicker2.Name = "dateTimePicker2";
            dateTimePicker2.Size = new Size(400, 39);
            dateTimePicker2.TabIndex = 1;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(229, 51);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(400, 39);
            dateTimePicker1.TabIndex = 0;
            // 
            // dgvHistory
            // 
            dgvHistory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHistory.Dock = DockStyle.Fill;
            dgvHistory.Location = new Point(0, 200);
            dgvHistory.Name = "dgvHistory";
            dgvHistory.ReadOnly = true;
            dgvHistory.RowHeadersWidth = 82;
            dgvHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHistory.Size = new Size(1574, 929);
            dgvHistory.TabIndex = 1;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(51, 51, 76);
            panel2.Controls.Add(lblTotalAmount);
            panel2.Dock = DockStyle.Bottom;
            panel2.Location = new Point(0, 929);
            panel2.Name = "panel2";
            panel2.Size = new Size(1574, 200);
            panel2.TabIndex = 2;
            // 
            // lblTotalAmount
            // 
            lblTotalAmount.AutoSize = true;
            lblTotalAmount.Font = new Font("Segoe UI", 12F);
            lblTotalAmount.ForeColor = Color.Snow;
            lblTotalAmount.Location = new Point(550, 146);
            lblTotalAmount.Name = "lblTotalAmount";
            lblTotalAmount.Size = new Size(282, 45);
            lblTotalAmount.TabIndex = 0;
            lblTotalAmount.Text = "Toplam Ciro: 0.00₺";
            // 
            // FrmSalesHistory
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1574, 1129);
            Controls.Add(panel2);
            Controls.Add(dgvHistory);
            Controls.Add(panel1);
            MinimumSize = new Size(1600, 1200);
            Name = "FrmSalesHistory";
            ShowIcon = false;
            Text = "Satış Geçmişi";
            Load += FrmSalesHistory_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHistory).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private DateTimePicker dateTimePicker2;
        private DateTimePicker dateTimePicker1;
        private DataGridView dgvHistory;
        private Panel panel2;
        private Label lblTotalAmount;
        private Button btnList;
        private Label label2;
        private Label label1;
    }
}