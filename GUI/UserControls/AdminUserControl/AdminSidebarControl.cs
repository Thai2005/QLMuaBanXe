using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLMuaBanXe
{
    public partial class AdminSidebarControl : UserControl
    {
        public EventHandler<string> onMenuSelected;
        public AdminSidebarControl()
        {
            InitializeComponent();

            this.btnNV.Click += SidebarButton_Click;
            this.btnThongKe.Click += SidebarButton_Click;
            this.btnDSTK.Click += SidebarButton_Click;
        }

        private void ResetButton(Guna2Button btn)
        {
            btn.FillColor = Color.Transparent;
            btn.ForeColor = Color.FromArgb(235, 235, 235);
        }
        private void ClearButtonStyles()
        {
            ResetButton(btnThongKe);
            ResetButton(btnDSTK);
            ResetButton(btnNV);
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
