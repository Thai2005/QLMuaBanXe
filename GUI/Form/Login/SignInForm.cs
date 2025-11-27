using QLMuaBanXe.BUS;
using System;
using System.Windows.Forms;

namespace QLMuaBanXe
{
    public partial class SignInForm : Form
    {
        private readonly SignUpBUS bus = new SignUpBUS();

        public SignInForm()
        {
            InitializeComponent();
            tbPass.UseSystemPasswordChar = true;

            btnDangKy.Click += btnDangKy_Click;
            btnExit.Click += btnExit_Click;
            llblDangNhap.LinkClicked += llblDangNhap_LinkedClick;
            cbPassword.CheckedChanged += chkShowPassword_CheckedChanged;
        }

        private void btnDangKy_Click(object sender, EventArgs e)
        {
            string tenDN = tbUser.Text.Trim();
            string passDN = tbPass.Text.Trim();

            try
            {
                bool success = bus.DangKyTaiKhoan(tenDN, passDN);

                if (success)
                {
                    MessageBox.Show("Đăng ký thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    new LoginForm().Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Đăng ký thất bại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn thoát không?", "Xác nhận thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                Application.Exit();
        }

        private void llblDangNhap_LinkedClick(object sender, LinkLabelLinkClickedEventArgs e)
        {
            new LoginForm().Show();
            this.Hide();
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            tbPass.UseSystemPasswordChar = !cbPassword.Checked;
        }
    }
}
