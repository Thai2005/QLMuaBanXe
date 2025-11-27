using QLMuaBanXe.BUS;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Excel = Microsoft.Office.Interop.Excel;

namespace QLMuaBanXe.EmployeeUserControl
{
    public partial class QLHoaDon : UserControl
    {
        private readonly QLHoaDonBUS bus = new QLHoaDonBUS();
        private const decimal TyGiaUSD = 25000m;

        public QLHoaDon()
        {
            InitializeComponent();

            LoadHoaDon();
            LoadCbMaXe();

            btnSua1.Enabled = false;
            btnXoa1.Enabled = false;
            btnSua2.Enabled = false;
            btnXoa2.Enabled = false;

            btnThem1.Click += btnThem1_Click;
            btnSua1.Click += btnSua1_Click;
            btnXoa1.Click += btnXoa1_Click;

            btnSua2.Click += btnSua2_Click;
            btnXoa2.Click += btnXoa2_Click;
            btnTimKiem2.Click += btnTimKiem2_Click;

            dgvHoaDon.SelectionChanged += dgvHoaDon_SelectionChanged;
            dgvChiTietHoaDon.CellClick += dgvChiTietHoaDon_CellClick;
            cbXepHang.SelectedIndexChanged += cbXepHang_SelectedIndexChanged;
            btnInHoaDon.Click += btnInHoaDon_Click;
        }

        private void LoadHoaDon()
        {
            dgvHoaDon.Rows.Clear();
            DataTable dt = bus.LoadHoaDon();

            foreach (DataRow row in dt.Rows)
            {
                dgvHoaDon.Rows.Add(
                    row["MaHD"].ToString(),
                    row["MaKH"].ToString(),
                    Convert.ToDateTime(row["NgayLap"]).ToString("dd/MM/yyyy"),
                    Convert.ToDecimal(row["TongTien"]).ToString("N0"),
                    row["MaNV"].ToString()
                );
            }

            if (dgvHoaDon.Rows.Count > 0)
            {
                dgvHoaDon.ClearSelection();
                dgvHoaDon.Rows[0].Selected = true;
                string maHD = dgvHoaDon.Rows[0].Cells[0].Value.ToString();
                LoadChiTietHoaDon(maHD);
            }
        }

        private void LoadChiTietHoaDon(string maHD)
        {
            dgvChiTietHoaDon.Rows.Clear();
            DataTable dt = bus.LoadChiTietHoaDon(maHD);

            foreach (DataRow row in dt.Rows)
            {
                dgvChiTietHoaDon.Rows.Add(
                    row["MaHD"].ToString(),
                    row["MaXe"].ToString(),
                    Convert.ToInt32(row["SoLuong"]),
                    Convert.ToDecimal(row["DonGia"]).ToString("N0")
                );
            }
        }

        private void LoadCbMaXe()
        {
            DataTable dt = bus.LoadXe();
            cbMaXe.DataSource = dt;
            cbMaXe.DisplayMember = "MaXe";
            cbMaXe.ValueMember = "MaXe";
            cbMaXe.SelectedIndex = -1;
        }


        private void btnThem1_Click(object sender, EventArgs e)
        {
            if (cbMaXe.SelectedItem == null || string.IsNullOrWhiteSpace(tbSoLuong.Text))
            {
                MessageBox.Show("Vui lòng chọn xe và nhập số lượng.");
                return;
            }

            string maHD = dgvHoaDon.CurrentRow?.Cells[0].Value.ToString();
            if (string.IsNullOrEmpty(maHD))
            {
                MessageBox.Show("Chọn Hóa Đơn trước.");
                return;
            }

            int soLuong = int.TryParse(tbSoLuong.Text, out int tmp) ? tmp : 0;
            if (soLuong <= 0)
            {
                MessageBox.Show("Số lượng không hợp lệ!");
                return;
            }

            bus.ThemChiTietHoaDon(maHD, cbMaXe.SelectedValue.ToString(), soLuong);
            LoadChiTietHoaDon(maHD);
            ClearAll1();
        }

        private void btnSua1_Click(object sender, EventArgs e)
        {
            if (dgvChiTietHoaDon.CurrentRow == null) return;

            string maHD = dgvChiTietHoaDon.CurrentRow.Cells[0].Value.ToString();
            string oldMaXe = dgvChiTietHoaDon.CurrentRow.Cells[1].Value.ToString();
            string newMaXe = cbMaXe.SelectedValue.ToString();
            int soLuong = int.TryParse(tbSoLuong.Text, out int tmp) ? tmp : 0;

            if (soLuong <= 0)
            {
                MessageBox.Show("Số lượng không hợp lệ!");
                return;
            }

            bus.SuaChiTietHoaDon(maHD, oldMaXe, newMaXe, soLuong);
            LoadChiTietHoaDon(maHD);
            LoadHoaDon();
            ClearAll1();
        }

        private void btnXoa1_Click(object sender, EventArgs e)
        {
            if (dgvChiTietHoaDon.CurrentRow == null) return;

            string maHD = dgvChiTietHoaDon.CurrentRow.Cells[0].Value.ToString();
            string maXe = dgvChiTietHoaDon.CurrentRow.Cells[1].Value.ToString();

            DialogResult dr = MessageBox.Show("Bạn có chắc chắn muốn xóa chi tiết hóa đơn này?", "Xác nhận", MessageBoxButtons.YesNo);
            if (dr == DialogResult.No) return;

            bus.XoaChiTietHoaDon(maHD, maXe);
            LoadChiTietHoaDon(maHD);
            LoadHoaDon();
            ClearAll1();
        }

        private void ClearAll1()
        {
            cbMaXe.SelectedIndex = -1;
            tbSoLuong.Clear();
            btnSua1.Enabled = false;
            btnXoa1.Enabled = false;
        }


        private void btnSua2_Click(object sender, EventArgs e)
        {
            if (dgvHoaDon.CurrentRow == null) return;

            string maHD = dgvHoaDon.CurrentRow.Cells["MaHD"].Value.ToString();
            bus.SuaHoaDon(maHD, tbMaKH.Text, dtpNgayLap.Value);
            LoadHoaDon();
            ClearAll2();
        }

        private void btnXoa2_Click(object sender, EventArgs e)
        {
            if (dgvHoaDon.CurrentRow == null) return;
            string maHD = dgvHoaDon.CurrentRow.Cells["MaHD"].Value.ToString();

            DialogResult dr = MessageBox.Show("Bạn có chắc chắn muốn xóa hóa đơn này? Toàn bộ chi tiết sẽ bị xóa.", "Xác nhận", MessageBoxButtons.YesNo);
            if (dr == DialogResult.No) return;

            bus.XoaHoaDon(maHD);
            LoadHoaDon();
            ClearAll2();
        }

        private void btnTimKiem2_Click(object sender, EventArgs e)
        {
            dgvHoaDon.Rows.Clear();
            DataTable dt = bus.LoadHoaDonByMaKH(tbMaKH.Text.Trim());

            foreach (DataRow row in dt.Rows)
            {
                dgvHoaDon.Rows.Add(
                    row["MaHD"].ToString(),
                    row["MaKH"].ToString(),
                    Convert.ToDateTime(row["NgayLap"]).ToString("dd/MM/yyyy"),
                    Convert.ToDecimal(row["TongTien"]).ToString("N0")
                );
            }
        }

        private void ClearAll2()
        {
            tbMaKH.Clear();
            dtpNgayLap.Value = DateTime.Now;
            btnSua2.Enabled = false;
            btnXoa2.Enabled = false;
        }


        private void dgvChiTietHoaDon_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvChiTietHoaDon.Rows[e.RowIndex];
            cbMaXe.SelectedValue = row.Cells["MaXe"].Value.ToString();
            tbSoLuong.Text = row.Cells["SoLuong"].Value.ToString();
            btnSua1.Enabled = true;
            btnXoa1.Enabled = true;
        }

        private void dgvHoaDon_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvHoaDon.CurrentRow == null) return;

            DataGridViewRow row = dgvHoaDon.CurrentRow;
            tbMaKH.Text = row.Cells["MaKH"].Value?.ToString() ?? "";
            if (DateTime.TryParse(row.Cells["NgayLap"].Value?.ToString(), out DateTime ngayLap))
                dtpNgayLap.Value = ngayLap;
            else
                dtpNgayLap.Value = DateTime.Today;

            string maHD = row.Cells["MaHD"].Value?.ToString();
            if (!string.IsNullOrEmpty(maHD))
                LoadChiTietHoaDon(maHD);

            btnSua2.Enabled = true;
            btnXoa2.Enabled = true;
        }


        private void cbXepHang_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbXepHang.SelectedItem == null) return;

            dgvHoaDon.Rows.Clear();
            DataTable dt = bus.LoadHoaDon();

            string selected = cbXepHang.SelectedItem.ToString();
            DataView dv = dt.DefaultView;

            if (selected == "Tiền cao nhất")
                dv.Sort = "TongTien DESC";
            else if (selected == "Tiền thấp nhất")
                dv.Sort = "TongTien ASC";

            foreach (DataRow row in dv.ToTable().Rows)
            {
                dgvHoaDon.Rows.Add(
                    row["MaHD"].ToString(),
                    row["MaKH"].ToString(),
                    Convert.ToDateTime(row["NgayLap"]).ToString("dd/MM/yyyy"),
                    Convert.ToDecimal(row["TongTien"]).ToString("N0")
                );
            }
        }
        private void btnInHoaDon_Click(object sender, EventArgs e)
        {
            if (dgvHoaDon.CurrentRow != null && dgvHoaDon.CurrentRow.Cells["MaHD"].Value != null)
            {
                string maHD = dgvHoaDon.CurrentRow.Cells["MaHD"].Value.ToString();
                FormHoaDonNV f = new FormHoaDonNV(maHD);
                f.ShowDialog();
            }
            else
            {
                MessageBox.Show("Chưa chọn hóa đơn để in!");
            }
        }


    }
}
