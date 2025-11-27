using QLMuaBanXe.DAL;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace QLMuaBanXe.EmployeeUserControl
{
    public partial class QLKho : UserControl
    {
        private readonly QLKhoDAL xeDAL = new QLKhoDAL();
        private string duongDanAnh = "";

        public QLKho()
        {
            InitializeComponent();
            LoadData();

            dgvDuLieu.SelectionChanged += dgvDuLieu_SelectionChanged;
            dgvDuLieu.CellClick += dgvDuLieu_CellClick;

            btnChonAnh.Click += btnChonAnh_Click;
            btnThemVaoDS.Click += btnThemVaoDS_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnTimKiem.Click += btnTimKiem_Click;
            btnClear.Click += btnClear_Click;

            btnSua.Enabled = false;
            btnXoa.Enabled = false;
        }

        private void LoadData()
        {
            dgvDuLieu.Rows.Clear();
            DataTable dt = xeDAL.LoadAll();
            foreach (DataRow row in dt.Rows)
            {
                int rowIndex = dgvDuLieu.Rows.Add(
                    row["MaXe"],
                    row["TenXe"],
                    row["HangXe"],
                    row["GiaBan"],
                    row["NamSX"],
                    row["SoLuong"],
                    row["TinhTrang"]
                );
                dgvDuLieu.Rows[rowIndex].Tag = row["Anh"]?.ToString() ?? "";
            }
        }

        private void LoadRowToForm(DataGridViewRow row)
        {
            tbTenXe.Text = row.Cells[1].Value.ToString();
            tbHangXe.Text = row.Cells[2].Value.ToString();
            tbDonGia.Text = row.Cells[3].Value.ToString();
            tbNamSX.Text = row.Cells[4].Value.ToString();
            tbSoLuong.Text = row.Cells[5].Value.ToString();
            duongDanAnh = row.Tag?.ToString() ?? "";

            pictureBox.Image = (!string.IsNullOrEmpty(duongDanAnh) && System.IO.File.Exists(duongDanAnh))
                               ? Image.FromFile(duongDanAnh)
                               : null;
        }

        private void ClearForm()
        {
            tbTenXe.Clear();
            tbHangXe.Clear();
            tbDonGia.Clear();
            tbNamSX.Clear();
            tbSoLuong.Clear();
            duongDanAnh = "";
            pictureBox.Image = null;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
        }

        private void btnChonAnh_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog { Filter = "Images|*.jpg;*.png;*.jpeg" };
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                duongDanAnh = ofd.FileName;
                pictureBox.Image = Image.FromFile(duongDanAnh);
            }
        }

        private void btnThemVaoDS_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;
            xeDAL.Them(tbTenXe.Text, tbHangXe.Text, tbNamSX.Text, decimal.Parse(tbDonGia.Text), int.Parse(tbSoLuong.Text), duongDanAnh);
            LoadData();
            ClearForm();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvDuLieu.CurrentRow == null) return;
            string maXe = dgvDuLieu.CurrentRow.Cells[0].Value.ToString();
            xeDAL.Sua(maXe, tbTenXe.Text, tbHangXe.Text, tbNamSX.Text, decimal.Parse(tbDonGia.Text), int.Parse(tbSoLuong.Text), duongDanAnh);
            LoadData();
            ClearForm();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvDuLieu.CurrentRow == null) return;
            string maXe = dgvDuLieu.CurrentRow.Cells[0].Value.ToString();
            if (MessageBox.Show("Bạn có chắc chắn muốn xóa xe này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                xeDAL.Xoa(maXe);
                LoadData();
                ClearForm();
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            DataTable dt = xeDAL.TimKiem(tbTenXe.Text.Trim(), tbHangXe.Text.Trim());
            dgvDuLieu.Rows.Clear();
            foreach (DataRow row in dt.Rows)
            {
                int rowIndex = dgvDuLieu.Rows.Add(
                    row["MaXe"],
                    row["TenXe"],
                    row["HangXe"],
                    row["GiaBan"],
                    row["NamSX"],
                    row["SoLuong"],
                    row["TinhTrang"]
                );
                dgvDuLieu.Rows[rowIndex].Tag = row["Anh"]?.ToString() ?? "";
            }
            dgvDuLieu.ClearSelection();
            ClearForm();
        }
        private bool ValidateInput()
        {
            // Tên xe
            if (string.IsNullOrWhiteSpace(tbTenXe.Text))
            {
                MessageBox.Show("Tên xe không được để trống!");
                tbTenXe.Focus();
                return false;
            }

            // Hãng xe
            if (string.IsNullOrWhiteSpace(tbHangXe.Text))
            {
                MessageBox.Show("Hãng xe không được để trống!");
                tbHangXe.Focus();
                return false;
            }

            // Năm sản xuất
            if (!int.TryParse(tbNamSX.Text, out int namSX) || namSX < 1900 || namSX > DateTime.Now.Year)
            {
                MessageBox.Show("Năm sản xuất không hợp lệ!");
                tbNamSX.Focus();
                return false;
            }

            // Giá bán
            if (!decimal.TryParse(tbDonGia.Text, out decimal giaBan) || giaBan <= 0)
            {
                MessageBox.Show("Giá bán không hợp lệ!");
                tbDonGia.Focus();
                return false;
            }

            // Số lượng
            if (!int.TryParse(tbSoLuong.Text, out int soLuong) || soLuong < 0)
            {
                MessageBox.Show("Số lượng không hợp lệ!");
                tbSoLuong.Focus();
                return false;
            }

            // Ảnh
            if (string.IsNullOrEmpty(duongDanAnh))
            {
                MessageBox.Show("Vui lòng chọn ảnh xe!");
                return false;
            }

            if (!System.IO.File.Exists(duongDanAnh))
            {
                MessageBox.Show("Đường dẫn ảnh không tồn tại!");
                return false;
            }

            return true;
        }

        private void btnClear_Click(object sender, EventArgs e) => ClearForm();

        private void dgvDuLieu_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvDuLieu.CurrentRow != null) LoadRowToForm(dgvDuLieu.CurrentRow);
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
