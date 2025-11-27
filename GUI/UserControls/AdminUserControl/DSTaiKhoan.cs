using System;
using System.Data;
using System.Windows.Forms;
using QLMuaBanXe.BUS;

namespace QLMuaBanXe.AdminUserControl
{
    public partial class DSTaiKhoan : UserControl
    {
        private readonly TaiKhoanBUS bus = new TaiKhoanBUS();

        public DSTaiKhoan()
        {
            InitializeComponent();
            LoadData();

            btnThemVaoDS.Click += btnThemVaoDS_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnClear.Click += btnClear_Click;
            btnTimKiem.Click += btnTimKiem_Click;
            dgvDuLieu.CellClick += dgvDuLieu_CellClick;
        }

        private void LoadData()
        {
            dgvDuLieu.Rows.Clear();
            DataTable dt = bus.LayDanhSachKhachHang();

            foreach (DataRow row in dt.Rows)
            {
                dgvDuLieu.Rows.Add(row["MaTK"], row["TenDN"], row["MatKhau"], row["VaiTro"]);
            }

            btnSua.Enabled = false;
            btnXoa.Enabled = false;
        }

        private void btnThemVaoDS_Click(object sender, EventArgs e)
        {
            if (bus.ThemTaiKhoan(tbTenDN.Text, tbMatKhau.Text, cbVaiTro.Text))
            {
                MessageBox.Show("Thêm thành công!");
                LoadData();
                ClearForm();
            }
            else MessageBox.Show("Lỗi: Vui lòng nhập đủ thông tin!");
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvDuLieu.CurrentRow == null) return;
            string maTK = dgvDuLieu.CurrentRow.Cells[0].Value.ToString();

            if (bus.CapNhatTaiKhoan(maTK, tbTenDN.Text, tbMatKhau.Text, cbVaiTro.Text))
            {
                MessageBox.Show("Cập nhật thành công!");
                LoadData();
            }
            else MessageBox.Show("Cập nhật thất bại!");
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvDuLieu.CurrentRow == null) return;
            string maTK = dgvDuLieu.CurrentRow.Cells[0].Value.ToString();

            if (MessageBox.Show("Xóa tài khoản này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                if (bus.XoaTaiKhoan(maTK))
                {
                    MessageBox.Show("Đã xóa thành công!");
                    LoadData();
                }
                else MessageBox.Show("Không thể xóa!");
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            DataTable dt = bus.TimKiem(tbTenDN.Text, tbMatKhau.Text, cbVaiTro.Text);
            dgvDuLieu.Rows.Clear();

            foreach (DataRow row in dt.Rows)
            {
                dgvDuLieu.Rows.Add(row["MaTK"], row["TenDN"], row["MatKhau"], row["VaiTro"]);
            }

            if (dgvDuLieu.Rows.Count == 0)
                MessageBox.Show("Không tìm thấy tài khoản phù hợp!");
        }

        private void dgvDuLieu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                tbTenDN.Text = dgvDuLieu.Rows[e.RowIndex].Cells[1].Value.ToString();
                tbMatKhau.Text = dgvDuLieu.Rows[e.RowIndex].Cells[2].Value.ToString();
                cbVaiTro.Text = dgvDuLieu.Rows[e.RowIndex].Cells[3].Value.ToString();
                btnSua.Enabled = true;
                btnXoa.Enabled = true;
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            tbTenDN.Clear();
            tbMatKhau.Clear();
            cbVaiTro.SelectedIndex = -1;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
        }

    }
}
