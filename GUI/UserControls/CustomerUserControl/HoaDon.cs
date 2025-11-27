using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using QLMuaBanXe.BUS;
using Excel = Microsoft.Office.Interop.Excel;

namespace QLMuaBanXe.CustomerUserControl
{
    public partial class HoaDon : UserControl
    {
        private readonly HoaDonBUS bus = new HoaDonBUS();

        public HoaDon()
        {
            InitializeComponent();
            LoadHoaDon();
            btnInHD.Enabled = false;
            btnInHD.Click += btnInHoaDon_Click;
            dgvHoaDon.SelectionChanged += dgvHoaDon_SelectionChanged;
        }

        private void LoadHoaDon()
        {
            dgvHoaDon.Rows.Clear();
            try
            {
                DataTable dt = bus.LoadHoaDon(CurrentUser.MaKH);
                foreach (DataRow row in dt.Rows)
                {
                    dgvHoaDon.Rows.Add(
                        row["MaHD"],
                        row["MaKH"],
                        ((DateTime)row["NgayLap"]).ToString("dd/MM/yyyy"),
                        Convert.ToDecimal(row["TongTien"]).ToString("N0")
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load Hóa Đơn: " + ex.Message);
            }
        }

        private void LoadChiTietHoaDon(string maHD)
        {
            dgvChiTietHoaDon.Rows.Clear();
            try
            {
                DataTable dt = bus.LoadChiTietHoaDon(maHD);
                foreach (DataRow row in dt.Rows)
                {
                    dgvChiTietHoaDon.Rows.Add(
                        row["MaHD"],
                        row["MaXe"],
                        Convert.ToInt32(row["SoLuong"]),
                        Convert.ToDecimal(row["DonGia"]).ToString("N0")
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load Chi Tiết Hóa Đơn: " + ex.Message);
            }
        }

        private void btnInHoaDon_Click(object sender, EventArgs e)
        {
            string maHD = null;

            if (dgvHoaDon.CurrentRow != null && dgvHoaDon.CurrentRow.Cells["MaHD"].Value != null)
                maHD = dgvHoaDon.CurrentRow.Cells["MaHD"].Value.ToString();

            FormHoaDonKH f;

            if (!string.IsNullOrEmpty(maHD))
                f = new FormHoaDonKH(CurrentUser.MaKH, maHD); 
            else
                f = new FormHoaDonKH(CurrentUser.MaKH);    

            f.ShowDialog();
        }

        private void dgvHoaDon_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvHoaDon.CurrentRow != null && dgvHoaDon.CurrentRow.Cells["MaHD"].Value != null)
            {
                string maHD = dgvHoaDon.CurrentRow.Cells["MaHD"].Value.ToString();
                btnInHD.Enabled = true;
                LoadChiTietHoaDon(maHD);
            }
            else
            {
                dgvChiTietHoaDon.Rows.Clear();
            }
        }
    }
}
