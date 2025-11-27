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
    public partial class SlideShow : UserControl
    {
        private List<string> slideImages = new List<string>()
        {
            @"Images\SlideShow\gallery1-desktop.jpg",
            @"Images\SlideShow\gallery2-desktop.jpg",
            @"Images\SlideShow\gallery3-desktop.jpg",
            @"Images\SlideShow\gallery4-desktop.jpg",
            @"Images\SlideShow\gallery5-desktop.jpg",
        };
        private int slideIndex = 0;
        public SlideShow()
        {
            InitializeComponent();
            this.Load += SlideShow_Load;
            btnNext.Click += btnNext_Click;
            btnPrev.Click += btnPrev_Click;
        }
        private void SlideShow_Load(object sender, EventArgs e)
        {
            if (slideImages.Count > 0)
                pbSlide.Image = Image.FromFile(slideImages[0]);

            timerSlide.Interval = 3000;
            timerSlide.Tick += TimerSlide_Tick;
            timerSlide.Start();
        }

        private void TimerSlide_Tick(object sender, EventArgs e)
        {
            slideIndex = (slideIndex + 1) % slideImages.Count;
            pbSlide.Image = Image.FromFile(slideImages[slideIndex]);
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            timerSlide.Stop();
            slideIndex = (slideIndex + 1) % slideImages.Count;
            pbSlide.Image = Image.FromFile(slideImages[slideIndex]);
            timerSlide.Start();
        }

        private void btnPrev_Click(object sender, EventArgs e)
        {
            timerSlide.Stop();
            slideIndex--;
            if (slideIndex < 0) slideIndex = slideImages.Count - 1;
            pbSlide.Image = Image.FromFile(slideImages[slideIndex]);
            timerSlide.Start();
        }
    }
}
