using QLMuaBanXe.BUS;
using QLMuaBanXe.DAL;
using System;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace QLMuaBanXe.CustomerUserControl
{
    public partial class DanhSachXe : UserControl
    {
        private readonly XeBUS bus = new XeBUS();

        public DanhSachXe()
        {
            InitializeComponent();
            this.Dock = DockStyle.Fill;
            btnClearAll.Click += BtnClearAll_Click;
            btnHoaDon.Click += BtnHoaDon_Click;

            SetupDataGridView();
            LoadData();
        }

        private void LoadData()
        {
            flpContent.Controls.Clear();
            var list = bus.GetAllXe();
            foreach (var item in list)
            {
                Image img = null;
                string picturePath = Path.Combine(Application.StartupPath, item.Anh);
                if (File.Exists(picturePath))
                    img = Image.FromFile(picturePath);

                var widget = new Widget()
                {
                    ItemName = item.TenXe,
                    Price = "$" + item.GiaUSD.ToString("N2"),
                    Picture = img
                };
                widget.Click += (s, e) => { AddToCart(item.TenXe, item.GiaUSD); };
                flpContent.Controls.Add(widget);
            }
        }

        private void AddToCart(string tenXe, double giaUSD)
        {
            bus.AddToCart(tenXe, giaUSD);
            UpdateGrid();
        }

        private void UpdateGrid()
        {
            guna2DataGridView1.Rows.Clear();
            foreach (var item in bus.GioHang)
            {
                guna2DataGridView1.Rows.Add(item.TenXe, item.SoLuong, "$" + item.GiaUSD.ToString("N2"), "$" + item.ThanhTien.ToString("N2"));
            }
            lblTongTien.Text = "Tổng: $" + bus.GetTongTien().ToString("N2");
        }

        private void BtnClearAll_Click(object sender, EventArgs e)
        {
            bus.ClearCart();
            UpdateGrid();
        }
        private void SetupDataGridView()
        {
            guna2DataGridView1.Columns.Clear();
            guna2DataGridView1.Columns.Add("TenXe", "Tên Xe");
            guna2DataGridView1.Columns.Add("SoLuong", "Số lượng");
            guna2DataGridView1.Columns.Add("GiaUSD", "Đơn giá (USD)");
            guna2DataGridView1.Columns.Add("ThanhTienUSD", "Thành tiền (USD)");

            guna2DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            guna2DataGridView1.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            guna2DataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            guna2DataGridView1.ReadOnly = true;
            guna2DataGridView1.AllowUserToAddRows = false;
        }
        private void BtnHoaDon_Click(object sender, EventArgs e)
        {
            string maKH = CurrentUser.MaKH; // hoặc lấy từ form đăng nhập
            bus.LuuHoaDon(maKH);
            MessageBox.Show("Lưu hóa đơn thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            UpdateGrid();
        }

    }
}
