using System;
using System.Data;
using System.Windows.Forms;
using SalesManagmentSystem.DataAccess;

namespace SalesManagmentSystem.Forms
{
    public partial class FrmSalesHistory : Form
    {
        public FrmSalesHistory()
        {
            InitializeComponent();
        }

        SalesHistoryDal _historyDal = new SalesHistoryDal();

        private void FrmSalesHistory_Load(object sender, EventArgs e)
        {
            dateTimePicker1.Value = DateTime.Now.Date;
            dateTimePicker2.Value = DateTime.Now.Date.AddDays(1).AddSeconds(-1);
            LoadSalesHistory();
        }

        void LoadSalesHistory()
        {
            try
            {
                DataTable dt = _historyDal.GetSalesHistoryByDate(dateTimePicker1.Value, dateTimePicker2.Value);
                dgvHistory.DataSource = dt;

                dgvHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvHistory.RowHeadersVisible = false;

                CalculateGrandTotal(dt);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        void CalculateGrandTotal(DataTable dt)
        {
            decimal totalTurnover = 0;
            foreach (DataRow row in dt.Rows)
            {
                if (row["Toplam Tutar"] != DBNull.Value)
                {
                    totalTurnover += Convert.ToDecimal(row["Toplam Tutar"]);
                }
            }
            lblTotalAmount.Text = "Toplam Ciro: " + totalTurnover.ToString("C2");
        }

        private void btnList_Click(object sender, EventArgs e)
        {
            LoadSalesHistory();
        }
    }
}