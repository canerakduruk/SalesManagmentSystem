using SalesManagmentSystem.DataAccess;
using SalesManagmentSystem.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace SalesManagmentSystem.Forms
{
    public partial class FrmSales : Form
    {
        public FrmSales()
        {
            InitializeComponent();
        }

        ProductDal _productDal = new ProductDal();
        CustomerDal _customerDal = new CustomerDal();
        CategoriesDal _categoryDal = new CategoriesDal();

        private void FrmSales_Load(object sender, EventArgs e)
        {
            LoadCustomers();
            LoadCategories();
            LoadProductButtons(0);
        }

        private void LoadCustomers()
        {
            DataTable dt = _customerDal.GetAll();
            cmbCustomers.DataSource = dt;
            cmbCustomers.DisplayMember = "CustomerName";
            cmbCustomers.ValueMember = "CustomerId";
            cmbCustomers.SelectedIndex = -1;
        }

        private void LoadCategories()
        {
            DataTable dt = _categoryDal.GetAll();
            DataRow row = dt.NewRow();
            row["CategoryId"] = 0;
            row["CategoryName"] = "Tüm Kategoriler";
            dt.Rows.InsertAt(row, 0);

            cmbCategory.DataSource = dt;
            cmbCategory.DisplayMember = "CategoryName";
            cmbCategory.ValueMember = "CategoryId";

            cmbCategory.SelectedIndexChanged += cmbCategory_SelectedIndexChanged;
        }

        private void LoadProductButtons(int categoryId)
        {
            flpProducts.Controls.Clear();
            DataTable dt;

            if (categoryId == 0)
            {
                dt = _productDal.GetAll();
            }
            else
            {
                dt = _productDal.GetProductsByCategoryId(categoryId);
            }

            foreach (DataRow row in dt.Rows)
            {
                Button btn = new Button();
                btn.Width = 300;
                btn.Height = 300;
                btn.BackColor = Color.SteelBlue;
                btn.ForeColor = Color.White;
                btn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                btn.FlatStyle = FlatStyle.Flat;
                btn.Margin = new Padding(5);

                string pName = row["ProductName"].ToString();
                decimal price = Convert.ToDecimal(row["Price"]);

                btn.Text = $"{pName}\n{price:C2}";
                btn.Tag = row;
                btn.Click += ProductBtn_Click;
                flpProducts.Controls.Add(btn);
            }
        }

        private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cmbCategory.SelectedValue != null)
                {
                    int catId = Convert.ToInt32(cmbCategory.SelectedValue);
                    LoadProductButtons(catId);
                }
            }
            catch { }
        }

        private void ProductBtn_Click(object sender, EventArgs e)
        {
            Button clickedBtn = (Button)sender;
            DataRow row = (DataRow)clickedBtn.Tag;

            int id = Convert.ToInt32(row["ProductId"]);
            string name = row["ProductName"].ToString();
            decimal price = Convert.ToDecimal(row["Price"]);

            AddToBasket(id, name, price);
        }

        private void AddToBasket(int id, string name, decimal price)
        {
            bool productExists = false;
            foreach (DataGridViewRow row in dgvBasket.Rows)
            {
                if (row.IsNewRow) continue;

                if (row.Cells["ProductId"].Value != null &&
                    Convert.ToInt32(row.Cells["ProductId"].Value) == id)
                {
                    int currentQty = Convert.ToInt32(row.Cells["Quantity"].Value);
                    row.Cells["Quantity"].Value = currentQty + 1;
                    row.Cells["TotalAmount"].Value = (currentQty + 1) * price;
                    productExists = true;
                    break;
                }
            }

            if (!productExists)
            {
                dgvBasket.Rows.Add(id, name, 1, price, price);
            }
            CalculateGrandTotal();
        }

        private void CalculateGrandTotal()
        {
            decimal grandTotal = 0;
            foreach (DataGridViewRow row in dgvBasket.Rows)
            {
                if (row.IsNewRow) continue;
                if (row.Cells["TotalAmount"].Value != null)
                {
                    grandTotal += Convert.ToDecimal(row.Cells["TotalAmount"].Value);
                }
            }
            lblTotalAmount.Text = grandTotal.ToString("C2");
        }

        private void dgvBasket_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvBasket.Rows[e.RowIndex];

            if (row.Cells["Quantity"].Value == null) return;

            int quantity = Convert.ToInt32(row.Cells["Quantity"].Value);

            if (quantity > 1)
            {
                quantity--;
                row.Cells["Quantity"].Value = quantity;
                decimal price = Convert.ToDecimal(row.Cells["Price"].Value);
                row.Cells["TotalAmount"].Value = quantity * price;
            }
            else
            {
                dgvBasket.Rows.RemoveAt(e.RowIndex);
            }
            CalculateGrandTotal();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            dgvBasket.Rows.Clear();
            lblTotalAmount.Text = "₺0.00";
            cmbCustomers.SelectedIndex = -1;
        }

        private void btnSale_Click(object sender, EventArgs e)
        {
            if (dgvBasket.Rows.Count == 0 || (dgvBasket.Rows.Count == 1 && dgvBasket.Rows[0].IsNewRow))
            {
                MessageBox.Show("Sepet boş!", "Uyarı");
                return;
            }

            List<BasketItem> satilacakUrunler = new List<BasketItem>();
            decimal toplamTutar = 0;

            foreach (DataGridViewRow row in dgvBasket.Rows)
            {
                if (row.IsNewRow) continue;
                if (row.Cells["ProductId"].Value == null) continue;

                BasketItem item = new BasketItem();
                item.ProductId = Convert.ToInt32(row.Cells["ProductId"].Value);
                item.ProductName = row.Cells["ProductName"].Value.ToString();
                item.UnitPrice = Convert.ToDecimal(row.Cells["Price"].Value);
                item.Quantity = Convert.ToInt32(row.Cells["Quantity"].Value);

                satilacakUrunler.Add(item);
                toplamTutar += (item.UnitPrice * item.Quantity);
            }

            int? selectedCustomerId = null;
            if (cmbCustomers.SelectedIndex != -1 && cmbCustomers.SelectedValue != null)
            {
                selectedCustomerId = Convert.ToInt32(cmbCustomers.SelectedValue);
            }

            SalesDal salesDal = new SalesDal();

            bool sonuc = salesDal.ProcessSale(satilacakUrunler, toplamTutar, selectedCustomerId);

            if (sonuc)
            {
                MessageBox.Show("Satış başarılı!", "Bilgi");
                dgvBasket.Rows.Clear();
                lblTotalAmount.Text = "₺0.00";
                cmbCustomers.SelectedIndex = -1;
            }
            else
            {
                MessageBox.Show("Hata oluştu!", "Hata");
            }
        }
    }
}