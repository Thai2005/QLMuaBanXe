using QLMuaBanXe.BUS;
using QLMuaBanXe.DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QLMuaBanXe.EmployeeUserControl
{
    public partial class LapHoaDon : UserControl
    {
        private readonly LapHoaDonBUS bus = new LapHoaDonBUS();
        private readonly LapHoaDonDAL hoaDonDAL = new LapHoaDonDAL();
        public LapHoaDon()
        {
            InitializeComponent();
            LoadData();

            btnClear.Click += btnClear_Click;
            btnThemVaoDS.Click += btnThemVaoDS_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnThemVaoHD.Click += btnThemVaoHD_Click;
            dgvDanhSach.CellClick += dgvDanhSach_CellClick;
            cbMaXe.SelectedIndexChanged += cbMaXe_SelectedIndexChanged;

            btnSua.Enabled = btnXoa.Enabled = false;
        }

        private void LoadData()
        {
            cbMaKH.DataSource = bus.LoadMaKH();
            cbMaKH.ValueMember = "MaKH";

            cbMaXe.DataSource = bus.LoadMaXe();
            cbMaXe.ValueMember = "MaXe";
        }

        private void cbMaXe_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbMaXe.SelectedValue != null)
            {
                decimal gia = bus.LayGiaXe(cbMaXe.SelectedValue.ToString());
                tbDonGia.Text = gia.ToString("N0");
            }
        }

        private void btnThemVaoDS_Click(object sender, EventArgs e)
        {
            if (cbMaKH.SelectedValue == null || cbMaXe.SelectedValue == null || string.IsNullOrEmpty(tbSoLuong.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            if (!int.TryParse(tbSoLuong.Text, out int soLuong))
            {
                MessageBox.Show("Số lượng không hợp lệ!");
                return;
            }

            if (!decimal.TryParse(tbDonGia.Text, out decimal donGia))
            {
                MessageBox.Show("Đơn giá không hợp lệ!");
                return;
            }

            dgvDanhSach.Rows.Add(cbMaKH.SelectedValue.ToString(), cbMaXe.SelectedValue.ToString(), soLuong, donGia, dtpNgayLap.Value);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            cbMaKH.SelectedIndex = cbMaXe.SelectedIndex = 0;
            tbSoLuong.Clear();
            tbDonGia.Clear();
            dtpNgayLap.Value = DateTime.Now;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvDanhSach.CurrentRow != null)
            {
                dgvDanhSach.CurrentRow.Cells[0].Value = cbMaKH.SelectedValue.ToString();
                dgvDanhSach.CurrentRow.Cells[1].Value = cbMaXe.SelectedValue.ToString();
                dgvDanhSach.CurrentRow.Cells[2].Value = tbSoLuong.Text;
                dgvDanhSach.CurrentRow.Cells[3].Value = tbDonGia.Text;
                dgvDanhSach.CurrentRow.Cells[4].Value = dtpNgayLap.Value;
                MessageBox.Show("Đã sửa!");
            }
            btnSua.Enabled = btnXoa.Enabled = false;
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvDanhSach.CurrentRow != null)
            {
                dgvDanhSach.Rows.RemoveAt(dgvDanhSach.CurrentRow.Index);
            }
            btnSua.Enabled = btnXoa.Enabled = false;
        }

        private void dgvDanhSach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvDanhSach.Rows[e.RowIndex];
                cbMaKH.SelectedValue = row.Cells[0].Value?.ToString();
                cbMaXe.SelectedValue = row.Cells[1].Value?.ToString();
                tbSoLuong.Text = row.Cells[2].Value?.ToString();
                tbDonGia.Text = row.Cells[3].Value?.ToString();
                dtpNgayLap.Value = row.Cells[4].Value != null ? (DateTime)row.Cells[4].Value : DateTime.Now;

                btnSua.Enabled = btnXoa.Enabled = true;
            }
        }

        private void btnThemVaoHD_Click(object sender, EventArgs e)
        {
            try
            {
                if (cbMaKH.SelectedIndex == -1)
                {
                    MessageBox.Show("Vui lòng chọn khách hàng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string maKH = cbMaKH.SelectedValue.ToString();

                // 1️⃣ Tạo danh sách chi tiết hóa đơn từ DataGridView
                var chiTiet = new List<(string MaXe, int SoLuong, decimal DonGia)>();
                foreach (DataGridViewRow row in dgvDanhSach.Rows)
                {
                    if (row.IsNewRow) continue; // bỏ dòng mới đang trống

                    string maXe = row.Cells["Column2"].Value?.ToString();
                    if (string.IsNullOrEmpty(maXe)) continue;

                    if (!int.TryParse(row.Cells["Column3"].Value?.ToString(), out int soLuong)) soLuong = 0;
                    if (!decimal.TryParse(row.Cells["Column4"].Value?.ToString(), out decimal donGia)) donGia = 0;

                    if (soLuong > 0 && donGia > 0)
                        chiTiet.Add((maXe, soLuong, donGia));
                }

                if (chiTiet.Count == 0)
                {
                    MessageBox.Show("Danh sách chi tiết hóa đơn trống.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 2️⃣ Gọi hàm lưu vào database
                hoaDonDAL.SaveHoaDon(maKH, chiTiet, hoaDonDAL.GetMaNV(CurrentUser.MaTK));

                // 3️⃣ Clear DataGridView sau khi lưu
                dgvDanhSach.Rows.Clear();

                MessageBox.Show("Thêm hóa đơn thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // 4️⃣ Reset input
                tbSoLuong.Clear();
                cbMaXe.SelectedIndex = -1;
                tbDonGia.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu hóa đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


    }
}
