using SalesManagmentSystem.DataAccess;
using SalesManagmentSystem.Forms;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SQLite;

namespace SalesManagmentSystem
{
    public partial class FrmMain : Form
    {
        public FrmMain()
        {
            InitializeComponent();
        }

        private void FrmMain_Load(object sender, EventArgs e)
        {
            DesignGrid(dgvRecentSales);
            DesignGrid(dgvTopProducts);

            LoadDashboardStats();
            LoadTableData();
        }

        void LoadDashboardStats()
        {
            SqlConnector db = new SqlConnector();
            using (SQLiteConnection conn = db.GetConnection())
            {
                try
                {
                    SQLiteCommand cmdProd = new SQLiteCommand("SELECT Count(*) FROM Products", conn);
                    SetLabelText("lblTotalProduct", cmdProd.ExecuteScalar().ToString());

                    SQLiteCommand cmdCust = new SQLiteCommand("SELECT Count(*) FROM Customers", conn);
                    SetLabelText("lblTotalCustomer", cmdCust.ExecuteScalar().ToString());

                    string today = DateTime.Now.ToString("yyyy-MM-dd");

                    string sqlTurnover = $"SELECT ifnull(Sum(TotalAmount), 0) FROM Sales WHERE SaleDate LIKE '{today}%'";
                    SQLiteCommand cmdTurnover = new SQLiteCommand(sqlTurnover, conn);
                    decimal turnover = Convert.ToDecimal(cmdTurnover.ExecuteScalar());
                    SetLabelText("lblTodayTurnover", turnover.ToString("C2"));

                    string sqlSaleCount = $"SELECT Count(*) FROM Sales WHERE SaleDate LIKE '{today}%'";
                    SQLiteCommand cmdSaleCount = new SQLiteCommand(sqlSaleCount, conn);
                    SetLabelText("lblTodaySalesCount", cmdSaleCount.ExecuteScalar().ToString());
                }
                catch { }
            }
        }

        void SetLabelText(string labelName, string value)
        {
            var labels = this.Controls.Find(labelName, true);
            if (labels.Length > 0)
            {
                ((Label)labels[0]).Text = value;
            }
        }

        void LoadTableData()
        {
            SqlConnector db = new SqlConnector();
            using (SQLiteConnection conn = db.GetConnection())
            {
                try
                {
                    string sqlRecent = @"SELECT s.Saleid as 'Fiş No', 
                                                c.CustomerName as 'Müşteri', 
                                                s.TotalAmount as 'Tutar', 
                                                s.SaleDate as 'Tarih'
                                         FROM Sales s
                                         LEFT JOIN Customers c ON s.CustomerId = c.CustomerId
                                         ORDER BY s.SaleDate DESC 
                                         LIMIT 10";

                    SQLiteDataAdapter da1 = new SQLiteDataAdapter(sqlRecent, conn);
                    DataTable dt1 = new DataTable();
                    da1.Fill(dt1);
                    if (dgvRecentSales != null) dgvRecentSales.DataSource = dt1;

                    string sqlTop = @"SELECT p.ProductName as 'Ürün Adı', 
                                             SUM(sd.Quantity) as 'Satılan Adet' 
                                      FROM SalesDetails sd
                                      JOIN Products p ON sd.ProductId = p.ProductId
                                      GROUP BY p.ProductName 
                                      ORDER BY 'Satılan Adet' DESC 
                                      LIMIT 5";

                    SQLiteDataAdapter da2 = new SQLiteDataAdapter(sqlTop, conn);
                    DataTable dt2 = new DataTable();
                    da2.Fill(dt2);
                    if (dgvTopProducts != null) dgvTopProducts.DataSource = dt2;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Liste yüklenirken hata: " + ex.Message);
                }
            }
        }

        void DesignGrid(DataGridView dgv)
        {
            if (dgv == null) return;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AllowUserToAddRows = false;
            dgv.ReadOnly = true;
            dgv.BackgroundColor = Color.WhiteSmoke;
            dgv.BorderStyle = BorderStyle.None;
        }

        private void btnProductManagment_Click(object sender, EventArgs e)
        {
            FrmAddProduct frm = new FrmAddProduct();
            frm.ShowDialog();
            LoadDashboardStats();
            LoadTableData();
        }

        private void btnSales_Click(object sender, EventArgs e)
        {
            FrmSales frm = new FrmSales();
            frm.ShowDialog();
            LoadDashboardStats();
            LoadTableData();
        }

        private void btnSalesHistory_Click(object sender, EventArgs e)
        {
            FrmSalesHistory frm = new FrmSalesHistory();
            frm.ShowDialog();
        }

        private void btnCustomers_Click(object sender, EventArgs e)
        {
            FrmCustomers frm = new FrmCustomers();
            frm.ShowDialog();
        }

        private void btnCategory_Click(object sender, EventArgs e)
        {
            FrmCategories frm = new FrmCategories();
            frm.ShowDialog();
        }

        private void btnData_Click(object sender, EventArgs e)
        {
            FrmStatistics frm = new FrmStatistics();
            frm.ShowDialog();
        }

        private void panel4_Paint(object sender, PaintEventArgs e) { }
    }
}