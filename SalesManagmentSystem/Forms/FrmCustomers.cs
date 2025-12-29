using SalesManagmentSystem.DataAccess;
using SalesManagmentSystem.Entities;
using System;
using System.Windows.Forms;

namespace SalesManagmentSystem.Forms
{
    public partial class FrmCustomers : Form
    {
        public FrmCustomers()
        {
            InitializeComponent();
        }

        CustomerDal _customerDal = new CustomerDal();
        int _selectedId = 0;

        private void FrmCustomers_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        void LoadData()
        {
            dgvCustomers.DataSource = _customerDal.GetAll();
            dgvCustomers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCustomers.RowHeadersVisible = false;
            if (dgvCustomers.Columns["CustomerId"] != null)
                dgvCustomers.Columns["CustomerId"].Visible = false;
        }

        void ClearInputs()
        {
            txtCustomerName.Clear();
            _selectedId = 0;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCustomerName.Text))
            {
                MessageBox.Show("Lütfen müşteri adı giriniz.");
                return;
            }

            try
            {
                Customer customer = new Customer
                {
                    CustomerName = txtCustomerName.Text.Trim()
                };

                _customerDal.Add(customer);
                MessageBox.Show("Müşteri Eklendi.");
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
                MessageBox.Show("Lütfen güncellenecek müşteriyi seçin.");
                return;
            }

            try
            {
                Customer customer = new Customer
                {
                    CustomerId = _selectedId,
                    CustomerName = txtCustomerName.Text.Trim()
                };

                _customerDal.Update(customer);
                MessageBox.Show("Müşteri Güncellendi.");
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
                MessageBox.Show("Lütfen silinecek müşteriyi seçin.");
                return;
            }

            if (MessageBox.Show("Bu müşteriyi silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    _customerDal.Delete(_selectedId);
                    MessageBox.Show("Müşteri Silindi.");
                    LoadData();
                    ClearInputs();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata: " + ex.Message);
                }
            }
        }

        private void dgvCustomers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvCustomers.Rows[e.RowIndex];
            _selectedId = Convert.ToInt32(row.Cells["CustomerId"].Value);
            txtCustomerName.Text = row.Cells["CustomerName"].Value.ToString();
        }
    }
}