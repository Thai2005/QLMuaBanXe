using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using QLMuaBanXe.DAL;
namespace QLMuaBanXe.GUI.General
{
    public partial class TrangChu : Form
    {
        private CustomerSidebarControl customer;
        private EmployeeSidebarControl employee;
        private AdminSidebarControl admin;

        private bool isMaximized = false;
        public TrangChu()
        {
            InitializeComponent();
            this.btnExit.Click += btnExit_Click;
            this.btnResize.Click += btnMaximize_Click;
            this.btnLogout.Click += btnLogout_Click;
            this.btnHoSo.Click += btnHoSo_Click;
            btnHome.Click += btnHome_Click;
            blform.ContainerControl = this;
            blform.ResizeForm = true;   
            blform.BorderRadius = 12;   // Bo góc tuỳ thích
            blform.AnimateWindow = true;
            blform.TransparentWhileDrag = true;
            blform.DockIndicatorTransparencyValue = 0.6D;
            blform.HasFormShadow = true;

            customer = new CustomerSidebarControl() { Dock = DockStyle.Top };
            employee = new EmployeeSidebarControl() { Dock = DockStyle.Top};
            admin = new AdminSidebarControl() { Dock = DockStyle.Top};


            customer.onMenuSelected += Sidebar_MenuSelected;
            employee.onMenuSelected += Sidebar_MenuSelected;
            admin.onMenuSelected += Sidebar_MenuSelected;

            LoadData();
            pnlMain.Controls.Add(new SlideShow() { Dock = DockStyle.Fill});
        }

        private void LoadData()
        {
            pnlSbContent.Controls.Clear();

            switch (CurrentUser.VaiTro)
            {
                case "Khách hàng":
                    pnlSbContent.Controls.Add(customer);
                    break;
                case "Nhân viên":
                    pnlSbContent.Controls.Add(employee);
                    break;
                case "Admin":
                    pnlSbContent.Controls.Add(employee);
                    pnlSbContent.Controls.Add(admin);
                    break;
            }
        }
        private void btnHoSo_Click(object sender, EventArgs e)
        {
            CapNhatThongTin cn = new CapNhatThongTin();
            cn.Show();
            this.Hide();
        }
        private void btnLogout_Click(object sender, EventArgs e)
        {
            LoginForm login = new LoginForm();
            login.Show();
            this.Hide();
        }
        private void btnMaximize_Click(object sender, EventArgs e)
        {
            if (!isMaximized)
            {
                this.WindowState = FormWindowState.Maximized;
                isMaximized = true;
            }
            else
            {
                this.WindowState = FormWindowState.Normal;
                isMaximized = false;
            }
        }
        private void btnHome_Click(object sender, EventArgs e)
        {
            pnlMain.Controls.Clear();
            pnlMain.Controls.Add(new SlideShow() { Dock = DockStyle.Fill });
        }
        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        private void AddUserControl(UserControl uc)
        {
            pnlMain.Controls.Clear(); 
            uc.Dock = DockStyle.Fill; 
            pnlMain.Controls.Add(uc);
        }
        private void Sidebar_MenuSelected(object sender, string menuName)
        {
            customer.ResetAllButtonColors();
            employee.ResetAllButtonColors();
            admin.ResetAllButtonColors();

            switch (menuName)
            {
                case "Danh sách xe":
                    AddUserControl(new CustomerUserControl.DanhSachXe());
                    break;
                case "Hóa đơn":
                    AddUserControl(new CustomerUserControl.HoaDon());
                    break;
                case "Quản lý khách hàng":
                    AddUserControl(new EmployeeUserControl.QLKhachHang());
                    break;
                case "Quản lý kho":
                    AddUserControl(new EmployeeUserControl.QLKho());
                    break;
                case "Quản lý hóa đơn":
                    AddUserControl(new EmployeeUserControl.QLHoaDon());
                    break;
                case "Danh sách tài khoản":
                    AddUserControl(new AdminUserControl.DSTaiKhoan());
                    break;
                case "Danh sách nhân viên":
                    AddUserControl(new AdminUserControl.DSNhanVien());
                    break;
                case "Thống kê/Báo cáo":
                    AddUserControl(new AdminUserControl.ThongKe());
                    break;
                case "Lập hóa đơn":
                    AddUserControl(new EmployeeUserControl.LapHoaDon());
                    break;
            }
            UserControl control = sender as UserControl;
            if (control != null)
            {
                foreach (Control c in control.Controls)
                {
                    if (c is Guna.UI2.WinForms.Guna2Button btn && btn.Text == menuName)
                    {
                        btn.FillColor = Color.FromArgb(212, 175, 55);
                        btn.ForeColor = Color.FromArgb(0, 28, 65);
                        break;
                    }
                }
            }
        }
    }
}
