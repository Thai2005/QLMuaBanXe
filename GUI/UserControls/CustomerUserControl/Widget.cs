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
    public partial class Widget : UserControl
    {
        private void EnableRecursiveClick(Control parent)
        {
            foreach (Control child in parent.Controls)
            {
                child.Click += (s, e) => this.OnClick(e);
                if (child.HasChildren)
                    EnableRecursiveClick(child);
            }
        }
        public Widget()
        {
            InitializeComponent();
            EnableRecursiveClick(this);
        }
        public string ItemName
        {
            get => lblName.Text;
            set => lblName.Text = value;
        }

        public string Price
        {
            get => lblCost.Text;
            set => lblCost.Text = value;
        }

        public Image Picture
        {
            get => guna2PictureBox1.Image;
            set => guna2PictureBox1.Image = value;
        }
    }
}
