using QLMuaBanXe.BUS;
using System;
using System.Data;
using System.Windows.Forms;

namespace QLMuaBanXe.AdminUserControl
{
    public partial class DSNhanVien : UserControl
    {
        private readonly NhanVienBUS bus = new NhanVienBUS();

        public DSNhanVien()
        {
            InitializeComponent();
            LoadData();

            btnThemVaoDS.Click += btnThemVaoDS_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnTimKiem.Click += btnTimKiem_Click;
            btnClear.Click += btnClear_Click;
            dgvDuLieu.CellClick += dgvDuLieu_CellClick;
        }

        private void LoadData()
        {
            try
            {
                dgvDuLieu.Rows.Clear();
                DataTable dt = bus.LayDanhSachNhanVien();
                foreach (DataRow row in dt.Rows)
                {
                    dgvDuLieu.Rows.Add(row["MaNV"], row["TenNV"], row["NgaySinh"],
                                       row["SDT"], row["DiaChi"], row["QueQuan"],
                                       row["ChucVu"], row["ThamNien"]);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load dữ liệu: " + ex.Message);
            }
        }

        private void btnThemVaoDS_Click(object sender, EventArgs e)
        {
            try
            {
                if (bus.ThemNhanVien(tbTenNV.Text, dtpNgaySinh.Value, tbSDT.Text, tbDiaChi.Text, tbQueQuan.Text))
                {
                    MessageBox.Show("✅ Thêm nhân viên thành công!");
                    LoadData();
                    ClearForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ " + ex.Message);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvDuLieu.CurrentRow == null) return;
            string maNV = dgvDuLieu.CurrentRow.Cells[0].Value.ToString();

            try
            {
                if (bus.SuaNhanVien(maNV, tbTenNV.Text, dtpNgaySinh.Value, tbSDT.Text, tbDiaChi.Text, tbQueQuan.Text))
                {
                    MessageBox.Show("✅ Cập nhật nhân viên thành công!");
                    LoadData();
                    ClearForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ " + ex.Message);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvDuLieu.CurrentRow == null) return;

            string maNV = dgvDuLieu.CurrentRow.Cells[0].Value.ToString();
            if (MessageBox.Show("Bạn có chắc muốn xóa?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    if (bus.XoaNhanVien(maNV))
                    {
                        MessageBox.Show("✅ Xóa nhân viên thành công!");
                        LoadData();
                        ClearForm();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("❌ " + ex.Message);
                }
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = bus.TimKiem(tbTenNV.Text, tbSDT.Text, tbDiaChi.Text, tbQueQuan.Text);
                dgvDuLieu.Rows.Clear();
                foreach (DataRow row in dt.Rows)
                {
                    dgvDuLieu.Rows.Add(row["MaNV"], row["TenNV"], row["NgaySinh"],
                                       row["SDT"], row["DiaChi"], row["QueQuan"],
                                       row["ChucVu"], row["ThamNien"]);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ " + ex.Message);
            }
        }

        private void dgvDuLieu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvDuLieu.Rows[e.RowIndex];
                tbTenNV.Text = row.Cells[1].Value.ToString();
                tbSDT.Text = row.Cells[3].Value.ToString();
                tbDiaChi.Text = row.Cells[4].Value.ToString();
                tbQueQuan.Text = row.Cells[5].Value.ToString();

                DateTime.TryParse(row.Cells[2].Value.ToString(), out DateTime ngaySinh);
                dtpNgaySinh.Value = ngaySinh;

                btnSua.Enabled = true;
                btnXoa.Enabled = true;
            }
        }

        private void btnClear_Click(object sender, EventArgs e) => ClearForm();

        private void ClearForm()
        {
            tbTenNV.Clear();
            tbSDT.Clear();
            tbDiaChi.Clear();
            tbQueQuan.Clear();
            dtpNgaySinh.Value = DateTime.Now;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
        }
    }
}
