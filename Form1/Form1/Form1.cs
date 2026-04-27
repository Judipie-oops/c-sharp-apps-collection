namespace Form1
{
    public partial class frm67 : Form
    {
        public frm67()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void txtBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnEnter_Click(object sender, EventArgs e)
        {
            lblOutput.Text = "Hello World as seen by " + txtBox1.Text;
            System.Diagnostics.Debug.WriteLine("Output " + txtBox1.Text + " to the console");
        }

        private void btnEnter_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtBox1_TextChanged_1(object sender, EventArgs e)
        {
            if (txtBox1.Text.Length > 0)
            {
                btnEnter.Visible = true;
            }
            else
            {
                btnEnter.Visible = false;
            }
        }
    }
}
