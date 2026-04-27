using System.Globalization;

namespace FineForOverdueBooks
{
    public partial class Form1 : Form
    {
        // Strings used for MessageBox validity check
        String MESSAGE = "Please enter a valid integer";
        String CAPTION = "Input Entry Error";
        public Form1()
        {
            InitializeComponent();
        }

        public void Main(double booksInput, double overdueInput, double twentyCentMult, double tenCentMult, double tenCentInsert, double weekRemove)
        {
            // Conversions for input strings to turn them into doubles
            double.TryParse(txtBooksInput.Text, out booksInput);
            double.TryParse(txtOverdueInput.Text, out overdueInput);
            // Validity checks
            var booksValidity = txtBooksInput.Text.IndexOfAny("1234567890".ToCharArray()) != -1;
            var overdueValidity = txtOverdueInput.Text.IndexOfAny("1234567890".ToCharArray()) != -1;

            // Check if text has been changed
            if ((txtBooksInput.Text.Length > 0) && (txtOverdueInput.Text.Length > 0))
            {
                // If inputs only contain numbers
                if ((booksValidity = true) && (overdueValidity = true))
                {
                    if (overdueInput > 7)
                    { // Calculation if days overdue is greater than a week
                        txtFeesOutput.Text = (booksInput * (((overdueInput - weekRemove) * twentyCentMult) + tenCentInsert)).ToString("C");
                    }
                    else
                    { // Calculation if days overdue is less than a week
                        txtFeesOutput.Text = (booksInput * (overdueInput * tenCentMult)).ToString("C");
                    }
                }
                else
                {
                    MessageBox.Show(MESSAGE, CAPTION, MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void txtBooksInput_TextChanged(object sender, EventArgs e)
        { // Runs function every time text is changed
            Main(0, 0, 0.2, 0.1, 0.7, 7);
        }

        private void txtOverdueInput_TextChanged(object sender, EventArgs e)
        { // Runs function every time text is changed
            Main(0, 0, 0.2, 0.1, 0.7, 7);
        }
    }
}
