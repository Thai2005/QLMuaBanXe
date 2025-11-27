using Guna.UI2.WinForms;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace QLMuaBanXe
{
    public partial class CustomerSidebarControl : UserControl
    {
        public event EventHandler<string> onMenuSelected;

        public CustomerSidebarControl()
        {
            InitializeComponent();

            btnDSXe.Click += SidebarButton_Click;
            btnHoaDon.Click += SidebarButton_Click;
        }

        private void ResetButton(Guna2Button btn)
        {
            btn.FillColor = Color.Transparent;
            btn.ForeColor = Color.FromArgb(235, 235, 235);
        }

        private void ClearButtonStyles()
        {
            ResetButton(btnHoaDon);
            ResetButton(btnDSXe);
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

        private void InitializeComponent()
        {
            this.btnHoaDon = new Guna.UI2.WinForms.Guna2Button();
            this.btnDSXe = new Guna.UI2.WinForms.Guna2Button();
            this.SuspendLayout();
            // 
            // btnHoaDon
            // 
            this.btnHoaDon.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnHoaDon.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnHoaDon.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnHoaDon.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnHoaDon.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnHoaDon.FillColor = System.Drawing.Color.Transparent;
            this.btnHoaDon.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHoaDon.ForeColor = System.Drawing.Color.White;
            this.btnHoaDon.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnHoaDon.ImageSize = new System.Drawing.Size(15, 15);
            this.btnHoaDon.Location = new System.Drawing.Point(0, 40);
            this.btnHoaDon.Name = "btnHoaDon";
            this.btnHoaDon.Size = new System.Drawing.Size(200, 40);
            this.btnHoaDon.TabIndex = 3;
            this.btnHoaDon.Text = "Hóa đơn";
            this.btnHoaDon.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // btnDSXe
            // 
            this.btnDSXe.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnDSXe.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnDSXe.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnDSXe.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnDSXe.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnDSXe.FillColor = System.Drawing.Color.Transparent;
            this.btnDSXe.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDSXe.ForeColor = System.Drawing.Color.White;
            this.btnDSXe.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnDSXe.ImageSize = new System.Drawing.Size(15, 15);
            this.btnDSXe.Location = new System.Drawing.Point(0, 0);
            this.btnDSXe.Name = "btnDSXe";
            this.btnDSXe.Size = new System.Drawing.Size(200, 40);
            this.btnDSXe.TabIndex = 2;
            this.btnDSXe.Text = "Danh sách xe";
            this.btnDSXe.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // CustomerSidebarControl
            // 
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.btnHoaDon);
            this.Controls.Add(this.btnDSXe);
            this.Name = "CustomerSidebarControl";
            this.Size = new System.Drawing.Size(200, 90);
            this.ResumeLayout(false);

        }
    }
}
