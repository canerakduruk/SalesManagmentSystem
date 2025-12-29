namespace SalesManagmentSystem.Forms
{
    partial class FrmStatistics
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
            flpStats = new FlowLayoutPanel();
            SuspendLayout();
            // 
            // flpStats
            // 
            flpStats.AutoScroll = true;
            flpStats.BackColor = Color.FromArgb(51, 51, 76);
            flpStats.Dock = DockStyle.Fill;
            flpStats.Location = new Point(0, 0);
            flpStats.Name = "flpStats";
            flpStats.Size = new Size(1351, 789);
            flpStats.TabIndex = 0;
            // 
            // FrmStatistics
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1351, 789);
            Controls.Add(flpStats);
            Name = "FrmStatistics";
            ShowIcon = false;
            Text = "Istatistik";
            Load += FrmStatistics_Load;
            ResumeLayout(false);
        }

        #endregion

        private FlowLayoutPanel flpStats;
    }
}