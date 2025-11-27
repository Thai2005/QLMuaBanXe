using QLMuaBanXe.DAL;
using System;
using System.Data;
using System.Windows.Forms;

namespace QLMuaBanXe.EmployeeUserControl
{
    public partial class QLKhachHang : UserControl
    {
        private readonly QLKhachHangDAL khDAL = new QLKhachHangDAL();

        public QLKhachHang()
        {
            InitializeComponent();
            LoadData();
            dgvDuLieu.SelectionChanged += dgvDuLieu_SelectionChanged;
            dgvDuLieu.CellClick += dgvDuLieu_CellClick;

            btnThemVaoDS.Click += btnThemVaoDS_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnClear.Click += btnClear_Click;
            btnTimKiem.Click += btnTimKiem_Click;

            btnSua.Enabled = false;
            btnXoa.Enabled = false;
        }

        private void LoadData()
        {
            dgvDuLieu.Rows.Clear();
            DataTable dt = khDAL.LoadAll();
            foreach (DataRow row in dt.Rows)
            {
                dgvDuLieu.Rows.Add(
                    row["MaKH"],
                    row["TenKH"],
                    Convert.ToDateTime(row["NgaySinh"]).ToString("yyyy-MM-dd"),
                    row["SDT"],
                    row["DiaChi"],
                    row["QueQuan"]
                );
            }
        }

        private void LoadRowToForm(DataGridViewRow row)
        {
            if (row == null) return;
            tbTenKH.Text = row.Cells[1].Value?.ToString() ?? "";
            tbSDT.Text = row.Cells[3].Value?.ToString() ?? "";
            tbDiaChi.Text = row.Cells[4].Value?.ToString() ?? "";
            tbQueQuan.Text = row.Cells[5].Value?.ToString() ?? "";
            dtpNgaySinh.Value = DateTime.TryParse(row.Cells[2].Value?.ToString(), out DateTime dt) ? dt : DateTime.Now;
        }

        private void ClearForm()
        {
            tbTenKH.Clear();
            tbSDT.Clear();
            tbDiaChi.Clear();
            tbQueQuan.Clear();
            dtpNgaySinh.Value = DateTime.Now;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
        }

        private bool ValidateInput()
        {
            // Tên khách hàng
            if (string.IsNullOrWhiteSpace(tbTenKH.Text))
            {
                MessageBox.Show("Tên khách hàng không được để trống!");
                tbTenKH.Focus();
                return false;
            }

            // Ngày sinh
            if (dtpNgaySinh.Value > DateTime.Now)
            {
                MessageBox.Show("Ngày sinh không được lớn hơn ngày hiện tại!");
                dtpNgaySinh.Focus();
                return false;
            }

            if ((DateTime.Now.Year - dtpNgaySinh.Value.Year) < 10)
            {
                MessageBox.Show("Khách hàng phải ít nhất 10 tuổi!");
                dtpNgaySinh.Focus();
                return false;
            }

            // Số điện thoại
            string sdt = tbSDT.Text.Trim();
            if (string.IsNullOrWhiteSpace(sdt))
            {
                MessageBox.Show("Số điện thoại không được để trống!");
                tbSDT.Focus();
                return false;
            }

            if (!long.TryParse(sdt, out _) || sdt.Length != 10)
            {
                MessageBox.Show("Số điện thoại phải gồm 10 chữ số!");
                tbSDT.Focus();
                return false;
            }

            // Địa chỉ
            if (string.IsNullOrWhiteSpace(tbDiaChi.Text))
            {
                MessageBox.Show("Địa chỉ không được để trống!");
                tbDiaChi.Focus();
                return false;
            }

            // Quê quán
            if (string.IsNullOrWhiteSpace(tbQueQuan.Text))
            {
                MessageBox.Show("Quê quán không được để trống!");
                tbQueQuan.Focus();
                return false;
            }

            return true;
        }

        private void btnThemVaoDS_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            khDAL.ThemKhachHangVaTaiKhoan(tbTenKH.Text, tbQueQuan.Text, dtpNgaySinh.Value, tbSDT.Text, tbDiaChi.Text);
            LoadData();
            ClearForm();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvDuLieu.CurrentRow == null) return;
            string maKH = dgvDuLieu.CurrentRow.Cells[0].Value.ToString();
            khDAL.Sua(maKH, tbTenKH.Text, tbQueQuan.Text, dtpNgaySinh.Value, tbSDT.Text, tbDiaChi.Text);
            LoadData();
            ClearForm();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvDuLieu.CurrentRow == null) return;
            string maKH = dgvDuLieu.CurrentRow.Cells[0].Value.ToString();
            DialogResult dr = MessageBox.Show("Xác nhận xóa?", "Xác nhận", MessageBoxButtons.YesNo);
            if (dr == DialogResult.Yes)
            {
                khDAL.Xoa(maKH);
                LoadData();
                ClearForm();
            }
        }

        private void btnClear_Click(object sender, EventArgs e) => ClearForm();

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            DataTable dt = khDAL.TimKiem(
                tbTenKH.Text.Trim(),
                tbDiaChi.Text.Trim(),
                tbQueQuan.Text.Trim(),
                tbSDT.Text.Trim()
            );
            dgvDuLieu.Rows.Clear();
            foreach (DataRow row in dt.Rows)
            {
                dgvDuLieu.Rows.Add(
                    row["MaKH"],
                    row["TenKH"],
                    Convert.ToDateTime(row["NgaySinh"]).ToString("yyyy-MM-dd"),
                    row["SDT"],
                    row["DiaChi"],
                    row["QueQuan"]
                );
            }
        }

        private void dgvDuLieu_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvDuLieu.CurrentRow != null)
                LoadRowToForm(dgvDuLieu.CurrentRow);
        }

        private void dgvDuLieu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                LoadRowToForm(dgvDuLieu.Rows[e.RowIndex]);
                btnSua.Enabled = true;
                btnXoa.Enabled = true;
            }
        }
    }
}
