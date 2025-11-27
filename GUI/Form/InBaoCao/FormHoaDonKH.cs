using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using System;
using System.IO;
using System.Windows.Forms;
using Excel = Microsoft.Office.Interop.Excel;
using QLMuaBanXe.CrystalReport;
namespace QLMuaBanXe
{
    public partial class FormHoaDonKH : Form
    {
        private readonly string maKH;
        private readonly string maHD; // null nếu muốn in tất cả

        // Constructor cho tất cả hóa đơn khách
        public FormHoaDonKH(string maKH)
        {
            InitializeComponent();
            this.maKH = maKH;
            this.maHD = null;
            this.Load += FormHoaDonKH_Load;
        }

        // Constructor cho 1 hóa đơn cụ thể
        public FormHoaDonKH(string maKH, string maHD)
        {
            InitializeComponent();
            this.maKH = maKH;
            this.maHD = maHD;
            this.Load += FormHoaDonKH_Load;
        }

        private void FormHoaDonKH_Load(object sender, EventArgs e)
        {
            LoadReport();
            crystalReportViewer1.ToolPanelView = CrystalDecisions.Windows.Forms.ToolPanelViewType.None;
        }

        private void LoadReport()
        {
            try
            {
                HoaDonKH report = new HoaDonKH();

                // Nếu có mã hóa đơn, lọc theo cả MaKH + MaHD
                if (!string.IsNullOrEmpty(maHD))
                {
                    report.SetParameterValue("MaKH", maKH);
                    report.SetParameterValue("MaHD", maHD);
                }
                else
                {
                    // Nếu không, in tất cả hóa đơn khách hàng
                    report.SetParameterValue("MaKH", maKH);
                    // Cần chắc chắn trong Crystal Report, MaHD parameter có Allow Null
                    report.SetParameterValue("MaHD", DBNull.Value);
                }

                crystalReportViewer1.ReportSource = report;
                crystalReportViewer1.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load Crystal Report: " + ex.Message);
            }
        }
    }
}
