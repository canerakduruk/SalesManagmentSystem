using System;
using System.Drawing;
using System.Windows.Forms;
using SalesManagmentSystem.DataAccess;
using SalesManagmentSystem.Entities;

namespace SalesManagmentSystem.Forms
{
    public partial class FrmStatistics : Form
    {
        public FrmStatistics()
        {
            InitializeComponent();
        }

        StatisticsDal _dal = new StatisticsDal();

        private void FrmStatistics_Load(object sender, EventArgs e)
        {
            flpStats.Controls.Clear();
            LoadCards();
        }

        private void LoadCards()
        {
            AddCard("Toplam Ciro", FormatCurrency(_dal.GetTotalRevenue()), Color.SeaGreen);
            AddCard("Ortalama Sepet", FormatCurrency(_dal.GetAverageBasketAmount()), Color.SeaGreen);
            AddCard("Bugünün Cirosu", FormatCurrency(_dal.GetTodayRevenue()), Color.SeaGreen);
            AddCard("Bu Ayın Cirosu", FormatCurrency(_dal.GetMonthRevenue()), Color.SeaGreen);
            AddCard("Depo Stok Değeri", FormatCurrency(_dal.GetTotalStockValue()), Color.SeaGreen);

            AddCard("Toplam Satış Sayısı", _dal.GetTotalSalesCount() + " İşlem", Color.SteelBlue);
            AddCard("Satılan Ürün Adeti", _dal.GetTotalProductsSold() + " Adet", Color.SteelBlue);
            AddCard("Stoktaki Ürün Adeti", _dal.GetTotalStockQuantity() + " Adet", Color.SteelBlue);
            AddCard("Toplam Müşteri", _dal.GetTotalCustomers() + " Kişi", Color.SteelBlue);
            AddCard("Ölü Stok (Hiç Satılmayan)", _dal.GetDeadStockCount() + " Çeşit", Color.Gray);

            AddCard("En Çok Satan Ürün", _dal.GetBestSellingProduct(), Color.DarkOrange);
            AddCard("En İyi Kategori", _dal.GetBestCategory(), Color.DarkOrange);
            AddCard("En İyi Müşteri", _dal.GetBestCustomer(), Color.DarkOrange);
            AddCard("En Yoğun Saat", _dal.GetBusiestHour(), Color.Purple);

            string criticalCount = _dal.GetCriticalStockCount();
            Color criticalColor = (criticalCount == "0") ? Color.SteelBlue : Color.Crimson;
            AddCard("Kritik Stok (<10)", criticalCount + " Ürün", criticalColor);
        }

        private void AddCard(string title, string value, Color sideColor)
        {
            Panel pnl = new Panel();
            pnl.Size = new Size(440, 200);
            pnl.BackColor = Color.White;
            pnl.Margin = new Padding(10);

            Panel pnlStrip = new Panel();
            pnlStrip.BackColor = sideColor;
            pnlStrip.Dock = DockStyle.Left;
            pnlStrip.Width = 5;
            pnl.Controls.Add(pnlStrip);

            Label lblTitle = new Label();
            lblTitle.Text = title;
            lblTitle.ForeColor = Color.Gray;
            lblTitle.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblTitle.Location = new Point(15, 15);
            lblTitle.AutoSize = true;
            pnl.Controls.Add(lblTitle);

            Label lblValue = new Label();
            lblValue.Text = value;
            lblValue.ForeColor = Color.Black;
            lblValue.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblValue.Location = new Point(15, 45);
            lblValue.AutoSize = true;
            lblValue.MaximumSize = new Size(190, 0);
            pnl.Controls.Add(lblValue);

            flpStats.Controls.Add(pnl);
        }

        private string FormatCurrency(string value)
        {
            if (decimal.TryParse(value, out decimal result))
            {
                return result.ToString("C2");
            }
            return value;
        }
    }
}