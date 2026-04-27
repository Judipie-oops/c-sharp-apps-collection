namespace workingWithBooleans
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            bool result = false;
            string strOutput = "";

            if (radioButton1.Checked)
            { // AND radio nutton selected, compute logical AND of the checkboxes
                result = checkBox1.Checked && checkBox2.Checked;
            }

            if (radioButton2.Checked)
            { // OR radio button selected, compute logical OR of the checkboxes
                result = checkBox1.Checked || checkBox2.Checked;
            }

            strOutput = "The result of your selected operation: " + result;
            textBox1.Text = strOutput;

            if (comboBox1.SelectedIndex > 1)
            {
                if (comboBox1.SelectedIndex == 2)
                {
                    strOutput = "The NOT of box 1 is: " + !(checkBox1.Checked);
                    textBox1.Text += Environment.NewLine + strOutput;
                }
                else if (comboBox1.SelectedIndex == 3)
                {
                    strOutput = "The NOT of box 2 is: " + !(checkBox2.Checked);
                    textBox1.Text += Environment.NewLine + strOutput;
                }
            }
        }
    }
}
