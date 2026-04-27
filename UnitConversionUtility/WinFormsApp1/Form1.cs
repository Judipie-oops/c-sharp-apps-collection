// Programmed by Jude D. Hakes: 20473
namespace WinFormsApp1
{
    public partial class frmMain : Form
    {
        bool result;
        double number = 0;
        DialogResult titular;
        public frmMain()
        {
            InitializeComponent();
        }

        private void txtLitter_TextChanged(object sender, EventArgs e)
        {
            if ((txtLiter.Text.Length > 0) && (txtLiter.Focused))
            {
                result = Double.TryParse(txtLiter.Text, out number);

                if (result)
                {
                    txtPint.Text = (number * 2.1133).ToString("N4");

                    txtQuart.Text = (number * 1.0567).ToString("N4");

                    txtGallon.Text = (number * 0.2642).ToString("N4");
                }
            }
        }

        private void txtPint_TextChanged(object sender, EventArgs e)
        {
            if ((txtPint.Text.Length > 0) && (txtPint.Focused))
            {
                result = Double.TryParse(txtPint.Text, out number);

                if (result)
                {
                    txtLiter.Text = (number * 0.4732).ToString("N4");

                    txtQuart.Text = (number / 2).ToString("N4");

                    txtGallon.Text = (number / 8).ToString("N4");
                }
            }
        }

        private void txtQuart_TextChanged(object sender, EventArgs e)
        {
            if ((txtQuart.Text.Length > 0) && (txtQuart.Focused))
            {
                result = Double.TryParse(txtQuart.Text, out number);

                if (result)
                {
                    txtLiter.Text = (number * 0.9464).ToString("N4");

                    txtPint.Text = (number * 2).ToString("N4");

                    txtGallon.Text = (number / 4).ToString("N4");
                }
            }
        }

        private void txtGallon_TextChanged(object sender, EventArgs e)
        {
            if ((txtGallon.Text.Length > 0) && (txtGallon.Focused))
            {
                result = Double.TryParse(txtGallon.Text, out number);

                if (result)
                {
                    txtLiter.Text = (number * 3.7854).ToString("N4");

                    txtPint.Text = (number * 8).ToString("N4");

                    txtQuart.Text = (number * 4).ToString("N4");
                }
            }
        }

        private void txtPound_TextChanged(object sender, EventArgs e)
        {
            if ((txtPound.Text.Length > 0) && (txtPound.Focused))
            {
                result = double.TryParse(txtPound.Text, out number);

                if (result)
                {
                    txtKg.Text = (number * 0.4536).ToString("N4");

                    txtOunce.Text = (number * 16).ToString("N4");

                    txtTon.Text = (number / 2000).ToString("N4");
                }
            }
        }

        private void txtKg_TextChanged(object sender, EventArgs e)
        {
            if ((txtKg.Text.Length > 0) && (txtKg.Focused))
            {
                result = double.TryParse(txtKg.Text, out number);

                if (result)
                {
                    txtPound.Text = (number * 2.2064).ToString("N4");

                    txtOunce.Text = (number * 35.274).ToString("N4");

                    txtTon.Text = (number / 907.185).ToString("N4");
                }
            }
        }

        private void txtOunce_TextChanged(object sender, EventArgs e)
        {
            if ((txtOunce.Text.Length > 0) && (txtOunce.Focused))
            {
                result = double.TryParse(txtOunce.Text, out number);

                if (result)
                {
                    txtPound.Text = (number / 16).ToString("N4");

                    txtKg.Text = (number * 0.0283).ToString("N4");

                    txtTon.Text = (number / 32000).ToString("N4");
                }
            }
        }

        private void txtTon_TextChanged(object sender, EventArgs e)
        {
            if ((txtTon.Text.Length > 0) && (txtTon.Focused))
            {
                result = double.TryParse(txtTon.Text, out number);

                if (result)
                {
                    txtPound.Text = (number * 2000).ToString("N4");

                    txtKg.Text = (number * 907.185).ToString("N4");

                    txtOunce.Text = (number * 32000).ToString("N4");
                }
            }
        }

        private void btnExit_Click(object sender, FormClosedEventArgs e)
        {
            titular = MessageBox.Show("Are you sure you wish to exit the Unit Conversion Utility?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (titular == DialogResult.Yes)
            {
                e.Cancel = false;
            }
            
            if (titular == DialogResult.No)
            {
                e.Cancel = true;
            }
        }
    }
}
