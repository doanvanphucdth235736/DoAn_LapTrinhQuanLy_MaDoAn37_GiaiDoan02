using System;
using QuanLyPhongTroTheoThang.Data;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyPhongTroTheoThang.Forms
{
    public partial class frmTenant : Form
    {
        QLPTDbContext context = new QLPTDbContext();
        bool isAddMode = false;
        bool isPopulating = false;
        bool isEditing = false;

        int selectedTenantId = 0;

        public frmTenant()
        {
            InitializeComponent();
        }

        private void frmTenant_Load(object sender, EventArgs e)
        {
            dgvTenant.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTenant.AutoGenerateColumns = false;

            dgvTenant.Columns.Clear();

            dgvTenant.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "TenantID",
                HeaderText = "Mã Khách Hàng",
                DataPropertyName = "TenantID",
                Width = 50,
                ReadOnly = true
            });

            dgvTenant.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "TenantName",
                HeaderText = "Tên khách",
                DataPropertyName = "TenantName"
            });

            dgvTenant.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "Phone",
                HeaderText = "SĐT",
                DataPropertyName = "Phone"
            });

            dgvTenant.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "CCCD",
                HeaderText = "CCCD",
                DataPropertyName = "CCCD"
            });

            dgvTenant.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTenant.ClearSelection();

            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            btnLuu.Enabled = false;

            LoadGrid();
        }

        private void LoadGrid()
        {
            dgvTenant.DataSource = context.Tenants
                .Select(t => new
                {
                    t.TenantID,
                    t.TenantName,
                    t.Phone,
                    t.CCCD
                })
                .ToList();
        }

        private void dgvTenant_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                isPopulating = true;

                var row = dgvTenant.Rows[e.RowIndex];

                selectedTenantId = Convert.ToInt32(row.Cells["TenantID"].Value);

                txtTenantName.Text = row.Cells["TenantName"].Value?.ToString() ?? "";
                txtPhone.Text = row.Cells["Phone"].Value?.ToString() ?? "";
                txtCCCD.Text = row.Cells["CCCD"].Value?.ToString() ?? "";

                isPopulating = false;

                btnSua.Enabled = true;
                btnXoa.Enabled = true;
                btnLuu.Enabled = false;

                isAddMode = false;
            }
        }


        private void SearchTenant()
        {
            var query = context.Tenants.AsQueryable();

            if (!string.IsNullOrWhiteSpace(txtTenantName.Text))
            {
                query = query.Where(t => t.TenantName.Contains(txtTenantName.Text));
            }

            if (!string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                query = query.Where(t => t.Phone.Contains(txtPhone.Text));
            }

            if (!string.IsNullOrWhiteSpace(txtCCCD.Text))
            {
                query = query.Where(t => t.CCCD.Contains(txtCCCD.Text));
            }

            dgvTenant.DataSource = query
                .Select(t => new
                {
                    t.TenantID,
                    t.TenantName,
                    t.Phone,
                    t.CCCD
                })
                .ToList();
            dgvTenant.Refresh();
        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {
            if (isPopulating || isEditing) return;
            SearchTenant();
        }

        private void txtPhone_TextChanged(object sender, EventArgs e)
        {
            if (isPopulating || isEditing) return;
            SearchTenant();
        }

        private void txtCCCD_TextChanged(object sender, EventArgs e)
        {
            if (isPopulating || isEditing) return;
            SearchTenant();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            isAddMode = true;

            txtTenantName.Clear();
            txtPhone.Clear();
            txtCCCD.Clear();

            selectedTenantId = 0;

            btnLuu.Enabled = true;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (selectedTenantId == 0)
            {
                MessageBox.Show("Vui lòng chọn khách hàng!");
                return;
            }

            isAddMode = false;
            isEditing = true;

            btnLuu.Enabled = true;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (txtTenantName.Text == "" || txtPhone.Text == "" || txtCCCD.Text == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            if (isAddMode)
            {
                Tenant tenant = new Tenant()
                {
                    TenantName = txtTenantName.Text,
                    Phone = txtPhone.Text,
                    CCCD = txtCCCD.Text
                };

                context.Tenants.Add(tenant);
                MessageBox.Show("Thêm thành công!");
            }
            else
            {
                Tenant tenant = context.Tenants.Find(selectedTenantId);

                if (tenant != null)
                {
                    tenant.TenantName = txtTenantName.Text;
                    tenant.Phone = txtPhone.Text;
                    tenant.CCCD = txtCCCD.Text;

                    MessageBox.Show("Cập nhật thành công!");
                }
            }

            context.SaveChanges();
            LoadGrid();
            isEditing = false;
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (selectedTenantId == 0)
            {
                MessageBox.Show("Vui lòng chọn khách hàng!");
                return;
            }

            var confirm = MessageBox.Show("Bạn có chắc muốn xóa không?",
                                         "Xác nhận",
                                         MessageBoxButtons.YesNo);

            if (confirm == DialogResult.Yes)
            {
                var tenant = context.Tenants.Find(selectedTenantId);

                if (tenant != null)
                {
                    context.Tenants.Remove(tenant);
                    context.SaveChanges();

                    LoadGrid();
                    btnHuyBo_Click(null, null);
                }
            }
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            txtTenantName.Clear();
            txtPhone.Clear();
            txtCCCD.Clear();

            selectedTenantId = 0;
            isEditing = false;

            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            btnLuu.Enabled = false;
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void NtnNhap_Click(object sender, EventArgs e)
        {

        }

        private void btnXuat_Click(object sender, EventArgs e)
        {

        }
    }
}

