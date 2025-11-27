using QLMuaBanXe.GUI.General;
using System;
using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace QLMuaBanXe
{
    public partial class EmployeeSidebarControl : UserControl
    {
        public event EventHandler<string> onMenuSelected;

        public EmployeeSidebarControl()
        {
            InitializeComponent();

            btnQLHoaDon.Click += SidebarButton_Click;
            btnQLKhachHang.Click += SidebarButton_Click;
            btnQLKho.Click += SidebarButton_Click;
            btnLapHoaDon.Click += SidebarButton_Click;
        }
        private void ClearButtonStyles()
        {
            ResetButton(btnQLHoaDon);
            ResetButton(btnQLKhachHang);
            ResetButton(btnQLKho);
            ResetButton(btnLapHoaDon);
        }

        private void ResetButton(Guna2Button btn)
        {
            btn.FillColor = Color.Transparent;
            btn.ForeColor = Color.FromArgb(235, 235, 235);
        }
        private void SidebarButton_Click(object sender, EventArgs e)
        {
            ClearButtonStyles();

            if (!(sender is Guna2Button))
                return;

            var clickedBtn = (Guna2Button)sender;

            clickedBtn.FillColor = Color.FromArgb(212, 175, 55);
            clickedBtn.ForeColor = Color.FromArgb(0, 28, 65);

            if (onMenuSelected != null)
                onMenuSelected(this, clickedBtn.Text);
        }

        public void ResetAllButtonColors()
        {
            foreach (Control c in Controls)
            {
                if (c is Guna2Button)
                {
                    var btn = (Guna2Button)c;
                    btn.FillColor = Color.Transparent;
                    btn.ForeColor = Color.FromArgb(235, 235, 235);
                }
            }
        }
    }
}
