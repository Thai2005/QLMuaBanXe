using QLMuaBanXe.BUS;
using QLMuaBanXe.DAL;
using QLMuaBanXe.GUI.General;
using System;
using System.Windows.Forms;

namespace QLMuaBanXe
{
    public partial class LoginForm : Form
    {
        private readonly LoginBUS loginBUS = new LoginBUS();

        public LoginForm()
        {
            InitializeComponent();
            tbPass.UseSystemPasswordChar = true;

            btnDangNhap.Click += btnDangNhap_Click;
            btnExit.Click += btnExit_Click;
            llblDangKy.LinkClicked += llblDangKy_LinkClicked;
            cbPassword.CheckedChanged += chkShowPassword_CheckedChanged;
        }
        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            // Thử đăng nhập
            if (loginBUS.DangNhap(tbLogin.Text, tbPass.Text, out string maTK, out string vaiTro))
            {
                // Lưu thông tin phiên đăng nhập
                CurrentUser.MaTK = maTK;
                CurrentUser.TenDN = tbLogin.Text;
                CurrentUser.VaiTro = vaiTro;

                // Lấy mã khách hàng nếu có
                CurrentUser.MaKH = loginBUS.LayMaKH(maTK);

                Form nextForm;

                // Nếu đăng nhập với vai trò khách hàng → kiểm tra lần đầu
                if (vaiTro == "Khách hàng")
                {
                    if (string.IsNullOrEmpty(CurrentUser.MaKH))
                    {
                        // Khách hàng lần đầu → cập nhật thông tin
                        nextForm = new CapNhatThongTin();
                    }
                    else
                    {
                        // Đã có thông tin → vào trang chủ
                        nextForm = new TrangChu();
                    }
                }
                else
                {
                    // Vai trò khác (Admin, Nhân viên...) → tự vào TrangChu
                    nextForm = new TrangChu();
                }

                nextForm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng");
            }
        }

        private void llblDangKy_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            new SignInForm().Show();
            this.Close();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn thoát không?",
                                "Xác nhận",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            tbPass.UseSystemPasswordChar = !cbPassword.Checked;
        }
    }
}
