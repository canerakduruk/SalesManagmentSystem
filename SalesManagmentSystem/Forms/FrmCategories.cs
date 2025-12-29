using SalesManagmentSystem.DataAccess;
using SalesManagmentSystem.Entities;
using System;
using System.Windows.Forms;

namespace SalesManagmentSystem.Forms
{
    public partial class FrmCategories : Form
    {
        public FrmCategories()
        {
            InitializeComponent();
        }

        CategoriesDal _dal = new CategoriesDal();
        int _selectedId = 0;

        private void FrmCategories_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        void LoadData()
        {
            dgvCategories.DataSource = _dal.GetAll();
            dgvCategories.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCategories.RowHeadersVisible = false;
            if (dgvCategories.Columns["Categoryid"] != null)
                dgvCategories.Columns["Categoryid"].Visible = false;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCategoryName.Text))
            {
                MessageBox.Show("Lütfen kategori adı giriniz.");
                return;
            }

            try
            {
                Category category = new Category();
                category.CategoryName = txtCategoryName.Text.Trim();

                _dal.Add(category);
                MessageBox.Show("Kategori eklendi.");
                LoadData();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedId == 0)
            {
                MessageBox.Show("Lütfen tablodan güncellenecek kategoriyi seçin.");
                return;
            }

            try
            {
                Category category = new Category();
                category.CategoryId = _selectedId;
                category.CategoryName = txtCategoryName.Text.Trim();

                _dal.Update(category);
                MessageBox.Show("Kategori güncellendi.");
                LoadData();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedId == 0)
            {
                MessageBox.Show("Lütfen silinecek kategoriyi seçin.");
                return;
            }

            DialogResult answer = MessageBox.Show("Bu kategoriyi silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (answer == DialogResult.Yes)
            {
                try
                {
                    _dal.Delete(_selectedId);
                    MessageBox.Show("Kategori silindi.");
                    LoadData();
                    ClearInputs();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata: " + ex.Message);
                }
            }
        }

        private void dgvCategories_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvCategories.Rows[e.RowIndex];
            _selectedId = Convert.ToInt32(row.Cells["Categoryid"].Value);
            txtCategoryName.Text = row.Cells["CategoryName"].Value.ToString();
        }

        void ClearInputs()
        {
            txtCategoryName.Clear();
            _selectedId = 0;
        }
    }
}