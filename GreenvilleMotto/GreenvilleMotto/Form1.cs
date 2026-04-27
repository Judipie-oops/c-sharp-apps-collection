namespace GreenvilleMotto
{
    public partial class GreenvilleMotto : Form
    {
        public GreenvilleMotto()
        {
            InitializeComponent();
        }

        private void btnInput_Click_1(object sender, EventArgs e)
        {
            if (btnInput.Enabled)
            {
                lblOutput.Visible = true;
            }
        }

        private void GreenvilleMotto_Load(object sender, EventArgs e)
        {

        }
    }
}
