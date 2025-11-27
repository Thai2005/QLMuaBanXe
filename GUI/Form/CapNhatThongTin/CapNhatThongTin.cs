using QLMuaBanXe.BUS;
using QLMuaBanXe.GUI.General;
using System;
using System.Data;
using System.Windows.Forms;

namespace QLMuaBanXe
{
    public partial class CapNhatThongTin : Form
    {
        private readonly CapNhatThongTinBUS bus = new CapNhatThongTinBUS();

        public CapNhatThongTin()
        {
            InitializeComponent();
            btnCapNhat.Click += BtnCapNhat_Click;
        }

        private void CapNhatThongTin_Load(object sender, EventArgs e)
        {
            LoadThongTin();
        }

        private void LoadThongTin()
        {
            DataTable dt = bus.LoadThongTin(CurrentUser.MaTK);
            if (dt.Rows.Count > 0)
            {
                var row = dt.Rows[0];

                tbHoTen.Text = row["TenKH"].ToString();
                tbQueQuan.Text = row["QueQuan"].ToString();
                tbSDT.Text = row["SDT"].ToString();
                tbDiaChi.Text = row["DiaChi"].ToString();

                if (row["NgaySinh"] != DBNull.Value)
                    dtpNgaySinh.Value = (DateTime)row["NgaySinh"];

                CurrentUser.MaKH = row["MaKH"].ToString();
            }
        }

        private void BtnCapNhat_Click(object sender, EventArgs e)
        {
            if (!bus.ValidateInputs(tbHoTen.Text, tbQueQuan.Text, tbSDT.Text, tbDiaChi.Text,
                                    dtpNgaySinh.Value, out string err))
            {
                MessageBox.Show("Vui lòng kiểm tra lại:\n" + err);
                return;
            }

            string maKH = bus.CapNhatThongTin(
                CurrentUser.MaTK,
                tbHoTen.Text,
                tbQueQuan.Text,
                dtpNgaySinh.Value,
                tbSDT.Text,
                tbDiaChi.Text
            );

            CurrentUser.MaKH = maKH;

            MessageBox.Show("Cập nhật thông tin thành công!");

            new TrangChu().Show();
            this.Hide();
        }
    }
}
