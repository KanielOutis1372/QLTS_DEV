using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace TNG_TaiSan.Component
{
    public partial class ucSoLuong : UserControl
    {
        public ucSoLuong()
        {
            InitializeComponent();
            this.SetStyle(ControlStyles.SupportsTransparentBackColor, true);
            this.BackColor = Color.Transparent;
            this.BackgroundImage = Properties.Resources.bg_white_70;
            this.BackgroundImageLayout = ImageLayout.Stretch;
        }
    }
}
