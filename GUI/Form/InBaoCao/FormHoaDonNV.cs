using System;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using QLMuaBanXe.CrystalReport;
namespace QLMuaBanXe
{
    public partial class FormHoaDonNV : Form
    {
        private readonly string maHD;

        public FormHoaDonNV(string maHD)
        {
            InitializeComponent();

            if (string.IsNullOrEmpty(maHD))
                throw new ArgumentNullException(nameof(maHD));

            this.maHD = maHD;
            this.Load += FormHoaDonNV_Load;
        }

        private void FormHoaDonNV_Load(object sender, EventArgs e)
        {
            LoadReport();
            crystalReportViewer1.ToolPanelView = CrystalDecisions.Windows.Forms.ToolPanelViewType.None;
            crystalReportViewer1.ShowExportButton = true;
        }

        private void LoadReport()
        {
            try
            {
                HoaDonNV report = new HoaDonNV();

                report.SetParameterValue("MaHD", maHD);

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
