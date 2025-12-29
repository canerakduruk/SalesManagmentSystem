using SalesManagmentSystem.DataAccess;
using SalesManagmentSystem.Entities;
using System;
using System.Windows.Forms;

namespace SalesManagmentSystem.Forms
{
    public partial class FrmAddProduct : Form
    {
        public FrmAddProduct()
        {
            InitializeComponent();
        }

        ProductDal _productDal = new ProductDal();
        CategoriesDal _categoriesDal = new CategoriesDal();
        int _selectedId = 0;

        private void FrmAddProduct_Load(object sender, EventArgs e)
        {
            LoadCategories();
            LoadData();
        }

        void LoadCategories()
        {
            cmbCategory.DataSource = _categoriesDal.GetAll();
            cmbCategory.DisplayMember = "CategoryName";
            cmbCategory.ValueMember = "CategoryId";
            cmbCategory.SelectedIndex = -1;
        }

        void LoadData()
        {
            dgvProducts.DataSource = _productDal.GetAll();
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            if (dgvProducts.Columns["ProductId"] != null) dgvProducts.Columns["ProductId"].Visible = false;
        }

        void ClearFields()
        {
            txtBarcodeNo.Clear();
            txtProductName.Clear();
            cmbCategory.SelectedIndex = -1;
            txtPrice.Clear();
            numStock.Value = 0;
            _selectedId = 0;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtPrice.Text, out decimal price))
            {
                MessageBox.Show("Lütfen geçerli bir fiyat giriniz");
                return;
            }

            if (cmbCategory.SelectedValue == null)
            {
                MessageBox.Show("Lütfen bir kategori seçiniz.");
                return;
            }

            try
            {
                Product product = new Product
                {
                    BarcodeNo = txtBarcodeNo.Text,
                    ProductName = txtProductName.Text,
                    CategoryId = Convert.ToInt32(cmbCategory.SelectedValue),
                    Price = price,
                    StockQuantity = (int)numStock.Value
                };

                _productDal.Add(product);
                MessageBox.Show("Ürün Eklendi!");
                LoadData();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedId == 0) return;

            if (!decimal.TryParse(txtPrice.Text, out decimal price))
            {
                MessageBox.Show("Geçerli bir fiyat giriniz.");
                return;
            }

            try
            {
                Product product = new Product
                {
                    ProductId = _selectedId,
                    BarcodeNo = txtBarcodeNo.Text,
                    ProductName = txtProductName.Text,
                    CategoryId = Convert.ToInt32(cmbCategory.SelectedValue),
                    Price = price,
                    StockQuantity = (int)numStock.Value
                };

                _productDal.Update(product);
                MessageBox.Show("Ürün Güncellendi!");
                LoadData();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedId == 0) return;

            if (MessageBox.Show("Silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                _productDal.Delete(_selectedId);
                LoadData();
                ClearFields();
            }
        }

        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvProducts.Rows[e.RowIndex];

            _selectedId = Convert.ToInt32(row.Cells["ProductId"].Value);

            if (row.Cells["Barcode"].Value != null)
                txtBarcodeNo.Text = row.Cells["Barcode"].Value.ToString();

            txtProductName.Text = row.Cells["ProductName"].Value.ToString();
            txtPrice.Text = row.Cells["Price"].Value.ToString();
            numStock.Value = Convert.ToInt32(row.Cells["StockQuantity"].Value);

            if (row.Cells["CategoryId"].Value != DBNull.Value)
            {
                cmbCategory.SelectedValue = row.Cells["CategoryId"].Value;
            }
        }
    }
}