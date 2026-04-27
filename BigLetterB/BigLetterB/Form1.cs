namespace BigLetterB
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox1.Text = "H\t\tH" + Environment.NewLine;
            textBox1.Text += "H\t\tH" + Environment.NewLine;
            textBox1.Text += "HHHHHHHHHHHHH" + Environment.NewLine;
            textBox1.Text += "H\t\tH" + Environment.NewLine;
            textBox1.Text += "H\t\tH" + Environment.NewLine;
        }
    }
}
