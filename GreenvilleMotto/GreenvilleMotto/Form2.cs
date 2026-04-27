using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GreenvilleMotto
{
    public partial class GreenvilleMotto2 : Form
    {
        public GreenvilleMotto2()
        {
            InitializeComponent();
        }

        private void lblOutput2_Click(object sender, EventArgs e)
        {

        }

        private void btnInput2_Click_1(object sender, EventArgs e)
        {
            if (btnInput2.Enabled)
            {
                lblOutput2.Visible = true;
            }
        }
    }
}
