using System;
using System.Data;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using QLMuaBanXe.BUS;

namespace QLMuaBanXe.AdminUserControl
{
    public partial class ThongKe : UserControl
    {
        private readonly ThongKeBUS bus = new ThongKeBUS();

        public ThongKe()
        {
            InitializeComponent();
            chartDoanhThu.Titles.Add("Biểu đồ doanh thu theo tháng");

            LoadChart();
            LoadTop5KhachHang();
            LoadThongKeTongQuan();
        }

        private void LoadChart()
        {
            try
            {
                DataTable dt = bus.LayDoanhThuTheoThang();

                chartDoanhThu.Series.Clear();
                chartDoanhThu.ChartAreas[0].AxisX.Title = "Tháng";
                chartDoanhThu.ChartAreas[0].AxisY.Title = "Doanh thu (VNĐ)";

                Series series = new Series("Doanh thu")
                {
                    ChartType = SeriesChartType.Column
                };

                foreach (DataRow row in dt.Rows)
                {
                    series.Points.AddXY("Tháng " + row["Thang"], row["DoanhThu"]);
                }

                chartDoanhThu.Series.Add(series);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải biểu đồ: " + ex.Message);
            }
        }

        private void LoadTop5KhachHang()
        {
            try
            {
                DataTable dt = bus.LayTop5KhachHang();
                dgvHoaDon.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải Top 5 khách hàng: " + ex.Message);
            }
        }

        private void LoadThongKeTongQuan()
        {
            try
            {
                double tongDoanhThu = bus.LayTongDoanhThu();
                double hoaDonMax = bus.LayHoaDonMax();
                int tongHoaDon = bus.LayTongSoHoaDon();

                lblTongDoanhThu.Text = tongDoanhThu.ToString("N2") + " USD";
                lblDonHangMax.Text = hoaDonMax.ToString("N2") + " USD";
                lblTongSoDonHang.Text = tongHoaDon.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải thống kê tổng quan: " + ex.Message);
            }
        }
    }
}
